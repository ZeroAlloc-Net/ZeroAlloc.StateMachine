using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;

namespace ZeroAlloc.StateMachine.Benchmarks;

// ── Self-benchmark ────────────────────────────────────────────────────────────
//
// Each category has one baseline: a hand-written enum and switch machine that does the same work
// (a compare-and-swap loop for the concurrent categories). A generated machine cannot beat it, so
// the Ratio column is the cost of using the generator. The category rows are:
//   Valid, Invalid, GuardAllowed, GuardBlocked, Concurrent, TimedHeartbeat.

[MemoryDiagnoser]
[HideColumns("Error", "StdDev", "Median", "RatioSD")]
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
[CategoriesColumn]
public class StateMachineBenchmarks
{
    private OrderMachine _machine = null!;
    private GuardedMachine _guarded = null!;
    private CircuitBreakerFsm _cb = null!;
    private BenchWatchdog _watchdog = null!;

    private HandWrittenOrderMachine _handOrder = null!;
    private HandWrittenGuardedMachine _handGuarded = null!;
    private HandWrittenCircuitBreaker _handCb = null!;
    private HandWrittenWatchdog _handWatchdog = null!;

    [GlobalSetup]
    public void Setup()
    {
        _machine = new OrderMachine();
        _guarded = new GuardedMachine();
        _cb      = new CircuitBreakerFsm();
        _watchdog = new BenchWatchdog();
        _watchdog.TryFire(WdTrigger.Start);   // Working, timer created and armed

        _handOrder = new HandWrittenOrderMachine();
        _handGuarded = new HandWrittenGuardedMachine();
        _handCb = new HandWrittenCircuitBreaker();
        _handWatchdog = new HandWrittenWatchdog();
        _handWatchdog.TryFire(WdTrigger.Start);
    }

    [GlobalCleanup]
    public void Cleanup()
    {
        _watchdog.Dispose();
        _handWatchdog.Dispose();
    }

    // ── Valid transition ──────────────────────────────────────────────────────

    [Benchmark(Baseline = true, Description = "Hand-written: valid (3-step cycle)")]
    [BenchmarkCategory("Valid")]
    public bool HandWritten_Valid()
    {
        _handOrder.TryFire(OrderTrigger.Submit);
        _handOrder.TryFire(OrderTrigger.Pay);
        var result = _handOrder.TryFire(OrderTrigger.Ship);
        _handOrder.Reset();
        return result;
    }

    [Benchmark(Description = "TryFire – valid (non-concurrent)")]
    [BenchmarkCategory("Valid")]
    public bool TryFire_Valid()
    {
        // Cycle through all three transitions; reset between iterations
        _machine.TryFire(OrderTrigger.Submit);
        _machine.TryFire(OrderTrigger.Pay);
        var result = _machine.TryFire(OrderTrigger.Ship);

        // The generated Reset() puts the machine back in its initial state in place, so the
        // row measures TryFire alone rather than a new machine per operation.
        _machine.Reset();
        return result;
    }

    // ── Invalid transition ────────────────────────────────────────────────────

    [Benchmark(Baseline = true, Description = "Hand-written: invalid")]
    [BenchmarkCategory("Invalid")]
    public bool HandWritten_Invalid() => _handOrder.TryFire(OrderTrigger.Pay);

    [Benchmark(Description = "TryFire – invalid (non-concurrent)")]
    [BenchmarkCategory("Invalid")]
    public bool TryFire_Invalid()
        // Pay is not valid from Idle — hits the default arm immediately
        => _machine.TryFire(OrderTrigger.Pay);

    // ── Guard allowed ─────────────────────────────────────────────────────────

    [Benchmark(Baseline = true, Description = "Hand-written: guard allowed")]
    [BenchmarkCategory("GuardAllowed")]
    public bool HandWritten_Guard_Allowed()
    {
        _handGuarded.SetAllow(true);
        var result = _handGuarded.TryFire(GuardedTrigger.Start);
        _handGuarded.Reset();
        return result;
    }

    [Benchmark(Description = "TryFire – guard allowed (non-concurrent)")]
    [BenchmarkCategory("GuardAllowed")]
    public bool TryFire_Guard_Allowed()
    {
        _guarded.SetAllow(true);
        var result = _guarded.TryFire(GuardedTrigger.Start);
        _guarded.Reset();
        return result;
    }

    // ── Guard blocked ─────────────────────────────────────────────────────────

    [Benchmark(Baseline = true, Description = "Hand-written: guard blocked")]
    [BenchmarkCategory("GuardBlocked")]
    public bool HandWritten_Guard_Blocked()
    {
        _handGuarded.SetAllow(false);
        return _handGuarded.TryFire(GuardedTrigger.Start);
    }

    [Benchmark(Description = "TryFire – guard blocked (non-concurrent)")]
    [BenchmarkCategory("GuardBlocked")]
    public bool TryFire_Guard_Blocked()
    {
        _guarded.SetAllow(false);
        return _guarded.TryFire(GuardedTrigger.Start); // stays Idle
    }

    // ── Concurrent: single caller (no contention) ─────────────────────────────

    [Benchmark(Baseline = true, Description = "Hand-written: CAS cycle (concurrent)")]
    [BenchmarkCategory("Concurrent")]
    public bool HandWritten_Concurrent_NoContention()
    {
        var result = _handCb.TryFire(CbTrigger.Trip);
        _handCb.TryFire(CbTrigger.Probe);
        _handCb.TryFire(CbTrigger.Reset);
        return result;
    }

    [Benchmark(Description = "TryFire – CAS, no contention (concurrent)")]
    [BenchmarkCategory("Concurrent")]
    public bool TryFire_Concurrent_NoContention()
    {
        var result = _cb.TryFire(CbTrigger.Trip);      // Closed → Open
        _cb.TryFire(CbTrigger.Probe);                  // Open → HalfOpen
        _cb.TryFire(CbTrigger.Reset);                  // HalfOpen → Closed
        return result;
    }

    // ── Timed: heartbeat on a timed state ─────────────────────────────────────

    [Benchmark(Baseline = true, Description = "Hand-written: timed heartbeat (one Timer.Change)")]
    [BenchmarkCategory("TimedHeartbeat")]
    public bool HandWritten_Timed_Heartbeat() => _handWatchdog.TryFire(WdTrigger.Heartbeat);

    [Benchmark(Description = "TryFire – timed heartbeat (Working to Working)")]
    [BenchmarkCategory("TimedHeartbeat")]
    public bool TryFire_Timed_Heartbeat() => _watchdog.TryFire(WdTrigger.Heartbeat);
}
