---
id: performance
title: Performance
sidebar_position: 7
---

# Performance

ZeroAlloc.StateMachine is designed so that `TryFire` allocates **zero bytes** on the managed heap: on every call of a machine without timed edges, and on every call of a timed machine after the first entry into each timed state, which creates that edge's `System.Threading.Timer` (144 B on .NET 10 and 11). `AllocationTests` pins these figures with exact equality for plain, guarded, concurrent, composite with history, struct, record, group and timed machines, so a regression and an improvement both fail CI. All benchmarks are measured with [BenchmarkDotNet](https://benchmarkdotnet.org/) (v0.15.8, .NET 10.0.16, Release mode, i9-12900HK).

## Head-to-head vs Stateless

<!-- BENCH:START -->
_Last refreshed: 2026-12-16. Measured 2026-12-16 on a dedicated laptop: i9-12900HK, Windows 11 10.0.26300, .NET SDK 11.0.101 running .NET 10.0.16, BenchmarkDotNet v0.15.8, on AC power in the high performance plan, out of process, three launches (`--launchCount 3`), not pinned to cores. Stateless 5.20.1. Allocations are exact. Speed is shown as same-run ratios; absolute timings are not published._

[Stateless](https://github.com/dotnet-state-machine/stateless) is the de-facto state-machine library in .NET — class-based, fluent configuration, runtime trigger dispatch. The benchmark builds the Stateless machine once, outside the measured body, and reports building it as its own row. ZA's source-generated switch dispatch is faster in every comparable scenario.

| Operation | Stateless time ÷ ZA's | Launch range | Stateless alloc | ZA alloc |
|---|---:|---:|---:|---:|
| Fire valid (3-step cycle) | **117×** | 116–119 | 3,624 B | **0 B** |
| Fire invalid | **9.8×** | 9.7–9.9 | 24 B | **0 B** |
| Guard allowed | ZA below resolution | | 1,824 B | **0 B** |
| Guard blocked | ZA below resolution | | 768 B | **0 B** |
| Construct a machine | **73×** | 72–74 | 3,168 B | 24 B |

Against a hand-written `enum` and `switch` baseline in the same run, ZA's valid cycle takes 1.23× (1.21–1.24) and its invalid trigger 0.92× (0.91–0.93). ZA's invalid trigger takes about 0.6 ns, which is near what BenchmarkDotNet can resolve, so read the 9.8× and the 0.92× as approximate. ZA's guard rows are below what BenchmarkDotNet can tell apart from an empty method while Stateless' are measurable, so no finite ratio can be given; Stateless' allowed guard takes 2.3 times (2.2–2.3) as long as its blocked one. Constructing a ZA machine allocates 24 B, the same as the hand-written machine.

ZA's rows allocate nothing in `TryFire`: the benchmark puts the machine back in its initial state with the generated `Reset()`, which writes the state field in place. Stateless' 3,624 B per 3-step cycle is what each `Fire` allocates: a `Dictionary<TTrigger, StateRepresentation>` walk that constructs trigger and transition info objects. The earlier 205× row rebuilt the Stateless machine inside the measured method and reported 7,600 B; it is replaced.

<!-- BENCH:END -->

## Self-benchmark

Measured 2026-12-16 on a dedicated laptop: i9-12900HK, Windows 11 10.0.26300, .NET SDK 11.0.101 running .NET 10.0.16, BenchmarkDotNet v0.15.8, on AC power in the high performance plan, out of process, three launches (`--launchCount 3`), not pinned to cores. `Ratio` is each row's mean time relative to the hand-written `enum` and `switch` baseline of the same category, with the lowest and highest ratio of the three launches in brackets. Every row allocates 0 B.

| Benchmark | Ratio | Launch range | Allocated |
|---|---:|---:|---:|
| TryFire – valid (non-concurrent) | 1.02 | 0.91–1.09 | 0 B |
| TryFire – invalid (non-concurrent) | 1.00 | 0.98–1.03 | 0 B |
| TryFire – guard allowed (non-concurrent) | below resolution ‡ | | 0 B |
| TryFire – guard blocked (non-concurrent) | below resolution ‡ | | 0 B |
| TryFire – CAS, no contention (concurrent) | 1.23 | 1.16–1.27 | 0 B |
| TryFire – timed heartbeat, `Working` to `Working` | 1.46 | 1.41–1.51 | 0 B |

The timed heartbeat is the timed machine's re-entry into a state with a timed edge: after the first entry has created the timer, each call re-arms it, and the baseline is one `Timer.Change`. The generated machine allocates nothing and takes about 1.5 times the single `Timer.Change` call.

The valid and guard-allowed benchmarks end in a terminal state, so each operation resets the machine with the generated `Reset()`. That is a field write and allocates nothing, so every row shows what `TryFire` itself costs.

‡ BenchmarkDotNet cannot tell these rows apart from an empty method call; the guard paths are too fast to measure accurately.

## What drives each result

**Valid transition (non-concurrent)** — hits the `(State, Trigger) switch` arm, calls `Fire` (state field write + `OnExit`/`OnEnter` dispatch), returns `true`. The benchmark cycles through all three transitions and resets the machine in place with `Reset()`, so nothing is allocated.

**Invalid trigger** — falls through to the `_ => false` default arm immediately. No state write, no hook dispatch. At a tenth of the valid transition's time it is close to the minimum measurable overhead of a switch expression.

**Guard allowed** — same path as a valid transition, plus one additional virtual-free partial method call (the guard predicate). Allocates nothing; the benchmark resets in place, as in the valid case.

**Guard blocked** — the guard predicate returns `false`, so the switch arm is selected but `Fire` is never called. No state write, no allocation. Duration is in the noise floor.

**Concurrent, no contention** — uses `Volatile.Read` + `Interlocked.CompareExchange`. The CAS succeeds on the first attempt (single caller), so there is no spin. The additional overhead vs. the non-concurrent path comes entirely from the memory-fence semantics of `Volatile.Read` and `CompareExchange`. Allocates 0 bytes — the nullable `TState?` intermediate is a value-type stack slot.

## Running the benchmarks yourself

```bash
cd benchmarks/ZeroAlloc.StateMachine.Benchmarks
dotnet run -c Release
```

BenchmarkDotNet will print a full results table including median, standard deviation, and the allocation column from `[MemoryDiagnoser]`.

To run a specific benchmark:

```bash
dotnet run -c Release --filter "*TryFire_Valid*"
```

## Design invariants

- **No boxing** — state and trigger are `enum` values stored as their underlying integer type. The concurrent path stores them as `long` to satisfy `Interlocked.CompareExchange`; the cast is a no-op at the CPU level.
- **No closures, no delegates** — `TryFire` is a plain switch expression. Nothing is captured, nothing is allocated.
- **No LINQ on the hot path** — the generated `switch` is a compile-time constant. All branching is resolved by the JIT to a direct jump table where the enum range permits it.
- **Struct machines** — declaring a `partial struct` instead of `partial class` eliminates the heap allocation for the machine itself. Useful for embedded/pooling scenarios. (Concurrent mode is not available on structs; the compiler will emit ZSM0004.)
