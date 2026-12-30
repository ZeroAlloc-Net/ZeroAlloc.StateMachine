using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using Stateless;

namespace ZeroAlloc.StateMachine.Benchmarks;

// Stateless is the de-facto state-machine library for .NET: class-based, fluent configuration,
// runtime trigger dispatch. ZA.StateMachine is source-generated switch dispatch.
//
// Every category has the same three rows: a hand-written enum and switch machine as the baseline,
// ZA.StateMachine, and Stateless. The categories are:
//   FireValid, FireInvalid, GuardAllowed, GuardBlocked, Construct.
//
// Stateless has no in-place reset, so its machines keep their state in an external field that the
// benchmark writes back to the initial state, the way ZA's generated Reset() writes its field. Every
// Stateless machine is built once in GlobalSetup. Building one is measured on its own, in the
// Construct category, so a Stateless row measures firing and not configuration.

[MemoryDiagnoser]
[HideColumns("Error", "StdDev", "Median", "RatioSD")]
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
[CategoriesColumn]
public class StatelessComparisonBenchmark
{
    // Hand-written baselines
    private HandWrittenOrderMachine _handOrder = null!;
    private HandWrittenGuardedMachine _handGuarded = null!;

    // ZA machines, put back in their initial state by the generated Reset() where the test
    // cycles to a terminal state
    private OrderMachine _zaMachine = null!;
    private GuardedMachine _zaGuarded = null!;

    // Stateless machines, built once. Their state lives in the external fields below.
    private StateMachine<OrderState, OrderTrigger> _statelessOrder = null!;
    private StateMachine<GuardedState, GuardedTrigger> _statelessGuarded = null!;
    private OrderState _statelessOrderState = OrderState.Idle;
    private GuardedState _statelessGuardedState = GuardedState.Idle;
    private bool _guardAllow;

    // Sinks for the Construct rows, so the JIT cannot drop the objects they build.
    private object? _sink;

    [GlobalSetup]
    public void Setup()
    {
        _handOrder = new HandWrittenOrderMachine();
        _handGuarded = new HandWrittenGuardedMachine();
        _zaMachine = new OrderMachine();
        _zaGuarded = new GuardedMachine();

        _statelessOrder = BuildStatelessOrder();
        _statelessGuarded = BuildStatelessGuarded();
    }

    private StateMachine<OrderState, OrderTrigger> BuildStatelessOrder()
    {
        var fsm = new StateMachine<OrderState, OrderTrigger>(
            () => _statelessOrderState, s => _statelessOrderState = s);
        fsm.Configure(OrderState.Idle).Permit(OrderTrigger.Submit, OrderState.Pending);
        fsm.Configure(OrderState.Pending).Permit(OrderTrigger.Pay, OrderState.Processing);
        fsm.Configure(OrderState.Processing).Permit(OrderTrigger.Ship, OrderState.Shipped);
        return fsm;
    }

    private StateMachine<GuardedState, GuardedTrigger> BuildStatelessGuarded()
    {
        var fsm = new StateMachine<GuardedState, GuardedTrigger>(
            () => _statelessGuardedState, s => _statelessGuardedState = s);
        fsm.Configure(GuardedState.Idle).PermitIf(GuardedTrigger.Start, GuardedState.Active, () => _guardAllow);
        return fsm;
    }

    // --- Fire valid (happy path) ---

    [Benchmark(Baseline = true, Description = "Hand-written: valid (3-step cycle)")]
    [BenchmarkCategory("FireValid")]
    public bool HandWritten_FireValid()
    {
        _handOrder.TryFire(OrderTrigger.Submit);
        _handOrder.TryFire(OrderTrigger.Pay);
        var ok = _handOrder.TryFire(OrderTrigger.Ship);
        _handOrder.Reset();
        return ok;
    }

    [Benchmark(Description = "ZA.StateMachine: TryFire valid (3-step cycle)")]
    [BenchmarkCategory("FireValid")]
    public bool Za_FireValid()
    {
        _zaMachine.TryFire(OrderTrigger.Submit);
        _zaMachine.TryFire(OrderTrigger.Pay);
        var ok = _zaMachine.TryFire(OrderTrigger.Ship);
        _zaMachine.Reset();
        return ok;
    }

    [Benchmark(Description = "Stateless: Fire valid (3-step cycle)")]
    [BenchmarkCategory("FireValid")]
    public OrderState Stateless_FireValid()
    {
        _statelessOrder.Fire(OrderTrigger.Submit);
        _statelessOrder.Fire(OrderTrigger.Pay);
        _statelessOrder.Fire(OrderTrigger.Ship);
        // The machine stays built; the reset is a write to its state field, as in ZA's Reset().
        var state = _statelessOrderState;
        _statelessOrderState = OrderState.Idle;
        return state;
    }

    // --- Fire invalid (rejected) ---

    [Benchmark(Baseline = true, Description = "Hand-written: invalid")]
    [BenchmarkCategory("FireInvalid")]
    public bool HandWritten_FireInvalid()
        => _handOrder.TryFire(OrderTrigger.Pay); // Pay invalid from Idle

    [Benchmark(Description = "ZA.StateMachine: TryFire invalid")]
    [BenchmarkCategory("FireInvalid")]
    public bool Za_FireInvalid()
        => _zaMachine.TryFire(OrderTrigger.Pay); // Pay invalid from Idle

    [Benchmark(Description = "Stateless: Fire invalid (no-op rejection)")]
    [BenchmarkCategory("FireInvalid")]
    public bool Stateless_FireInvalid()
    {
        // Stateless throws InvalidOperationException on invalid trigger by default.
        // To compare fairly with TryFire (which returns false), we use CanFire +
        // Fire-or-skip pattern, mirroring real-world defensive usage.
        if (_statelessOrder.CanFire(OrderTrigger.Pay)) // From Idle: Pay is invalid → false
        {
            _statelessOrder.Fire(OrderTrigger.Pay);
            return true;
        }
        return false;
    }

    // --- Guard allowed ---

    [Benchmark(Baseline = true, Description = "Hand-written: guard allowed")]
    [BenchmarkCategory("GuardAllowed")]
    public bool HandWritten_GuardAllowed()
    {
        _handGuarded.SetAllow(true);
        var ok = _handGuarded.TryFire(GuardedTrigger.Start);
        _handGuarded.Reset();
        return ok;
    }

    [Benchmark(Description = "ZA.StateMachine: TryFire with guard (allowed)")]
    [BenchmarkCategory("GuardAllowed")]
    public bool Za_GuardAllowed()
    {
        _zaGuarded.SetAllow(true);
        var ok = _zaGuarded.TryFire(GuardedTrigger.Start);
        _zaGuarded.Reset();
        return ok;
    }

    [Benchmark(Description = "Stateless: Fire with guard (allowed)")]
    [BenchmarkCategory("GuardAllowed")]
    public bool Stateless_GuardAllowed()
    {
        _guardAllow = true;
        if (_statelessGuarded.CanFire(GuardedTrigger.Start))
        {
            _statelessGuarded.Fire(GuardedTrigger.Start);
            _statelessGuardedState = GuardedState.Idle; // reset: a field write
            return true;
        }
        return false;
    }

    // --- Guard blocked ---

    [Benchmark(Baseline = true, Description = "Hand-written: guard blocked")]
    [BenchmarkCategory("GuardBlocked")]
    public bool HandWritten_GuardBlocked()
    {
        _handGuarded.SetAllow(false);
        return _handGuarded.TryFire(GuardedTrigger.Start);
    }

    [Benchmark(Description = "ZA.StateMachine: TryFire with guard (blocked)")]
    [BenchmarkCategory("GuardBlocked")]
    public bool Za_GuardBlocked()
    {
        _zaGuarded.SetAllow(false);
        return _zaGuarded.TryFire(GuardedTrigger.Start); // stays Idle
    }

    [Benchmark(Description = "Stateless: Fire with guard (blocked)")]
    [BenchmarkCategory("GuardBlocked")]
    public bool Stateless_GuardBlocked()
    {
        _guardAllow = false;
        return _statelessGuarded.CanFire(GuardedTrigger.Start); // false → stays Idle
    }

    // --- Construct: building one machine ---
    // This is where the old Stateless rows' 7,600 B came from: they rebuilt the machine on every call.

    [Benchmark(Baseline = true, Description = "Hand-written: construct")]
    [BenchmarkCategory("Construct")]
    public object HandWritten_Construct() => _sink = new HandWrittenOrderMachine();

    [Benchmark(Description = "ZA.StateMachine: construct")]
    [BenchmarkCategory("Construct")]
    public object Za_Construct() => _sink = new OrderMachine();

    [Benchmark(Description = "Stateless: construct (new machine and three Permit calls)")]
    [BenchmarkCategory("Construct")]
    public object Stateless_Construct() => _sink = BuildStatelessOrder();
}
