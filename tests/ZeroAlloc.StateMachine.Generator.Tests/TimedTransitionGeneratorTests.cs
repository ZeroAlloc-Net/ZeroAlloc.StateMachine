namespace ZeroAlloc.StateMachine.Generator.Tests;

public class TimedTransitionGeneratorTests
{
    [Fact]
    public void SingleTimedEdge()
    {
        var source = """
            using ZeroAlloc.StateMachine;

            namespace MyApp;

            public enum WdState { Idle, Working, Dead }
            public enum WdTrigger { Start, Heartbeat, Timeout }

            [StateMachine(InitialState = "Idle", Concurrent = true)]
            [Transition<WdState, WdTrigger>(From = WdState.Idle,    On = WdTrigger.Start,    To = WdState.Working)]
            [Transition<WdState, WdTrigger>(From = WdState.Working, On = WdTrigger.Heartbeat, To = WdState.Working)]
            [Transition<WdState, WdTrigger>(From = WdState.Working, On = WdTrigger.Timeout,   To = WdState.Dead, AfterMs = 5000)]
            [Terminal<WdState>(State = WdState.Dead)]
            public partial class Watchdog { }
            """;

        TestHelper.Verify<StateMachineGenerator>(source);
    }

    [Fact]
    public void MultipleTimedEdges()
    {
        var source = """
            using ZeroAlloc.StateMachine;

            namespace MyApp;

            public enum MS { A, B, C }
            public enum MT { ToB, ToC, Reset }

            [StateMachine(InitialState = "A", Concurrent = true)]
            [Transition<MS, MT>(From = MS.A, On = MT.ToB,   To = MS.B, AfterMs = 1000)]
            [Transition<MS, MT>(From = MS.B, On = MT.ToC,   To = MS.C, AfterMs = 2000)]
            [Transition<MS, MT>(From = MS.C, On = MT.Reset, To = MS.A)]
            public partial class Multi { }
            """;

        TestHelper.Verify<StateMachineGenerator>(source);
    }

    private const string WatchdogSource = """
        using ZeroAlloc.StateMachine;

        namespace MyApp;

        public enum WdState { Idle, Working, Dead }
        public enum WdTrigger { Start, Heartbeat, Timeout }

        [StateMachine(InitialState = "Idle", Concurrent = true)]
        [Transition<WdState, WdTrigger>(From = WdState.Idle,    On = WdTrigger.Start,    To = WdState.Working)]
        [Transition<WdState, WdTrigger>(From = WdState.Working, On = WdTrigger.Heartbeat, To = WdState.Working)]
        [Transition<WdState, WdTrigger>(From = WdState.Working, On = WdTrigger.Timeout,   To = WdState.Dead, AfterMs = 5000)]
        [Terminal<WdState>(State = WdState.Dead)]
        public partial class Watchdog { }
        """;

    [Fact]
    public void A_transition_that_keeps_the_timed_state_re_arms_without_disarming_first()
    {
        // Working -> Working on Heartbeat must cost one Timer.Change, not a disarm and an arm.
        var generated = TestHelper.GetGeneratedSource<StateMachineGenerator>(WatchdogSource);

        generated.Should().Contain("if (current == global::MyApp.WdState.Working && next.Value != global::MyApp.WdState.Working)");
        generated.Split("Change(System.Threading.Timeout.Infinite", StringSplitOptions.None).Length.Should().Be(1 + 1 + 1,
            "one disarm in TryFire and one in ArmInitialStateTimers");
        generated.Split("__t.Change(5000", StringSplitOptions.None).Length.Should().Be(1 + 2,
            "one arm in TryFire and one in ArmInitialStateTimers");
    }

    [Fact]
    public void The_timer_callback_ignores_a_call_queued_before_the_last_arm()
    {
        var generated = TestHelper.GetGeneratedSource<StateMachineGenerator>(WatchdogSource);

        generated.Should().Contain("static s => ((Watchdog)s!).__OnTimer_Working_Timeout(),");
        generated.Should().Contain("if (System.Environment.TickCount64 < System.Threading.Volatile.Read(ref _due_Working_Timeout)) return;");
        // The due time is published inside the CAS success branch, before the hooks run.
        generated.IndexOf("Volatile.Write(ref _due_Working_Timeout, System.Environment.TickCount64 + 5000)", StringComparison.Ordinal)
            .Should().BePositive()
            .And.BeLessThan(generated.IndexOf("OnExit(current, trigger);", StringComparison.Ordinal));
    }
}
