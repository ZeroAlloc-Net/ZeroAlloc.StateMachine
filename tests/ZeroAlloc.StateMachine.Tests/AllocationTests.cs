using ZeroAlloc.TestHelpers;

namespace ZeroAlloc.StateMachine.Tests;

// TryFire and the generated Reset allocate nothing, on every path the benchmarks measure.
// The machines here have no hooks that allocate, so any byte counted comes from generated code.
public class AllocationTests
{
    private const int Iterations = 10_000;
    // Restore on TestHierMachine: 64 B, the host object plus the sub-machine it constructs.
    private const long Expected_RestoreComposite = 64;
    // First entry into a timed state: 144 B, one System.Threading.Timer, its timer-queue entry and
    // the callback state they hold.
    private const long Expected_TimerFirstEntry = 144;

    [Fact]
    public void TryFire_ValidCycle_WithReset_AllocatesNothing()
    {
        var machine = new GatedOrderMachine();
        machine.SetAllow(true);
        AllocationGate.AssertBudget(0, Iterations, () =>
        {
            machine.TryFire(GatedTrigger.Submit);
            machine.TryFire(GatedTrigger.Pay);
            machine.TryFire(GatedTrigger.Ship);
            machine.Reset();
        }, "TryFire valid cycle + Reset");
        machine.Current.Should().Be(GatedState.Idle);
    }

    [Fact]
    public void TryFire_Invalid_AllocatesNothing()
    {
        var machine = new GatedOrderMachine();
        AllocationGate.AssertBudget(0, Iterations, () => machine.TryFire(GatedTrigger.Pay), "TryFire invalid");
        machine.Current.Should().Be(GatedState.Idle);
    }

    [Fact]
    public void TryFire_GuardAllowed_WithReset_AllocatesNothing()
    {
        // The README's "Guard allowed" row: the guarded Submit transition fires, then Reset.
        var machine = new GatedOrderMachine();
        machine.SetAllow(true);
        AllocationGate.AssertBudget(0, Iterations, () =>
        {
            machine.TryFire(GatedTrigger.Submit);
            machine.Reset();
        }, "TryFire guard allowed + Reset");
        machine.Current.Should().Be(GatedState.Idle);
    }

    [Fact]
    public void TryFire_GuardBlocked_AllocatesNothing()
    {
        var machine = new GatedOrderMachine();
        machine.SetAllow(false);
        AllocationGate.AssertBudget(0, Iterations, () => machine.TryFire(GatedTrigger.Submit), "TryFire guard blocked");
        machine.Current.Should().Be(GatedState.Idle);
    }

    [Fact]
    public void TryFire_Concurrent_Cycle_AllocatesNothing()
    {
        var machine = new CircuitBreakerFsm();
        AllocationGate.AssertBudget(0, Iterations, () =>
        {
            machine.TryFire(CbTrigger.Trip);
            machine.TryFire(CbTrigger.Probe);
            machine.TryFire(CbTrigger.Reset);
        }, "concurrent TryFire cycle");
        machine.Current.Should().Be(CbState.Closed);
    }

    // ── Exact figures: every call on every host shape ────────────────────────────────────────
    // MeasureBytesPerCall returns the bytes one call allocates, rounded up, so a figure is pinned
    // with equality and a regression and an improvement both fail the gate. Every non-zero figure
    // says what the bytes are.

    private static void Exact(long expected, Action action, string label, int iterations = Iterations)
    {
        var actual = AllocationGate.MeasureBytesPerCall(iterations, action);
        actual.Should().Be(expected, label);
    }

    [Fact]
    public void Composite_SubMachine_TryFire_And_History_Cycle_AllocatesNothing()
    {
        // Start enters the composite and arms the sub-machine, DataReceived is handled by the
        // sub-machine, Suspend saves history, Resume restores it, Complete leaves, Reset resets
        // the sub-machine.
        var m = new TestHierMachine();
        Exact(0, () =>
        {
            m.TryFire(HTrigger.Start);
            m.TryFire(HTrigger.DataReceived);
            m.TryFire(HTrigger.Suspend);
            m.TryFire(HTrigger.Resume);
            m.TryFire(HTrigger.Complete);
            m.Reset();
        }, "composite cycle with history and Reset");
        m.Current.Should().Be(HOuterState.Idle);
    }

    [Fact]
    public void Composite_SubMachine_Invalid_AllocatesNothing()
    {
        var m = new TestHierMachine();
        m.TryFire(HTrigger.Start);
        Exact(0, () => m.TryFire(HTrigger.Resume), // no edge in Loading or in its sub-machine
            "composite invalid");
    }

    [Fact]
    public void Struct_Composite_Cycle_AllocatesNothing()
    {
        var m = new StructParentOfStructFsm();
        Exact(0, () =>
        {
            m.TryFire(StructTrigger.Start);
            m.TryFire(StructTrigger.DataReceived);
            m.TryFire(StructTrigger.Suspend);
            m.TryFire(StructTrigger.Start);
            m.Reset();
        }, "struct composite cycle with history and Reset");
        m.Current.Should().Be(StructOuterState.Idle);
    }

    [Fact]
    public void Struct_Machine_Cycle_AllocatesNothing()
    {
        var m = new StructLightSwitch();
        Exact(0, () =>
        {
            m.TryFire(SwitchTrigger.Flip);
            m.TryFire(SwitchTrigger.Flip);
        }, "struct machine cycle");
    }

    [Fact]
    public void Record_Machines_Cycle_AllocatesNothing()
    {
        var record = new RecordMachineTests.RecordSwitch();
        Exact(0, () =>
        {
            record.TryFire(SwitchTrigger.Flip);
            record.TryFire(SwitchTrigger.Flip);
        }, "record machine cycle, whose OnEnterOff hook increments a counter");

        var recordStruct = new RecordMachineTests.RecordStructSwitch();
        Exact(0, () =>
        {
            recordStruct.TryFire(SwitchTrigger.Flip);
            recordStruct.TryFire(SwitchTrigger.Flip);
        }, "record struct machine cycle");
    }

    [Fact]
    public void Group_Parts_TryFire_AllocatesNothing()
    {
        using var g = new GateGroup();
        Exact(0, () =>
        {
            g.TryFireOp(OpT.Start);     // arms the Op part's timer, created by the first iteration
            g.TryFireOp(OpT.Stop);      // disarms it
            g.TryFireLink(ConnT.Connect);
            g.TryFireLink(ConnT.Disconnect);
            g.TryFireLink(ConnT.Disconnect); // invalid
        }, "group parts cycle");
        g.OpCurrent.Should().Be(OpS.Idle);
    }

    [Fact]
    public void Restore_Allocates_TheMachineAndItsSubMachines()
    {
        // Restore builds a new machine, so it allocates by design. The figure is the host plus the
        // sub-machine it owns, and it pins the cost of building a composite.
        TestHierMachine? last = null;
        Exact(Expected_RestoreComposite, () => last = TestHierMachine.Restore(HOuterState.Loading),
            "Restore on a composite: the host plus its sub-machine");
        last!.Current.Should().Be(HOuterState.Loading);
    }

    // ── Timed edges ───────────────────────────────────────────────────────────────────────────

    [Fact]
    public void Timed_FirstEntry_AllocatesTheTimer_Once()
    {
        // The first entry into a timed state creates the System.Threading.Timer for that edge, so
        // it allocates. Construction is measured on its own and subtracted, because the machine
        // is rebuilt for every call here.
        var construct = AllocationGate.MeasureBytesPerCall(Iterations, () => new GateWatchdog().Dispose());
        var constructAndEnter = AllocationGate.MeasureBytesPerCall(Iterations, () =>
        {
            var w = new GateWatchdog();
            w.TryFire(WdTrigger.Start);
            w.Dispose();
        });
        (constructAndEnter - construct).Should().Be(Expected_TimerFirstEntry,
            "the first entry into a timed state: one Timer and its timer-queue entry");
    }

    [Fact]
    public void Timed_Heartbeat_SteadyState_AllocatesNothing()
    {
        using var w = new GateWatchdog();
        w.TryFire(WdTrigger.Start);   // creates the timer; the gate measures what follows
        Exact(0, () => w.TryFire(WdTrigger.Heartbeat), "timed heartbeat after the first entry");
        w.Current.Should().Be(WdState.Working);
    }

    [Fact]
    public void Timed_EnterLeaveCycle_SteadyState_AllocatesNothing()
    {
        // Idle -> Working arms the existing timer, Heartbeat re-arms it, Reset disarms it again.
        using var w = new GateWatchdog();
        w.TryFire(WdTrigger.Start);
        w.Reset();
        Exact(0, () =>
        {
            w.TryFire(WdTrigger.Start);
            w.TryFire(WdTrigger.Heartbeat);
            w.Reset();
        }, "timed enter, heartbeat and Reset after the first entry");
        w.Current.Should().Be(WdState.Idle);
    }
}
