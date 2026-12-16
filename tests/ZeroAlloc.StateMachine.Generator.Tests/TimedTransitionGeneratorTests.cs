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
    public void A_transition_that_keeps_the_timed_state_re_arms_with_one_change()
    {
        // Working -> Working on Heartbeat must cost one Timer.Change, not a disarm and an arm. TryFire
        // only calls SyncTimer, which holds the one arm and the one disarm.
        var generated = TestHelper.GetGeneratedSource<StateMachineGenerator>(WatchdogSource);

        generated.Should().Contain("if (current == global::MyApp.WdState.Working || next.Value == global::MyApp.WdState.Working)");
        var tryFire = generated[generated.IndexOf("public bool TryFire", StringComparison.Ordinal)..generated.IndexOf("private void SyncTimer_Working_Timeout", StringComparison.Ordinal)];
        tryFire.Should().NotContain(".Change(", "the timer is maintained by SyncTimer, once per transition");
        var sync = generated[generated.IndexOf("private void SyncTimer_Working_Timeout", StringComparison.Ordinal)..generated.IndexOf("private void __OnTimer_Working_Timeout", StringComparison.Ordinal)];
        sync.Split("__t.Change(5000", StringSplitOptions.None).Length.Should().Be(2, "one arm");
        sync.Split("Change(System.Threading.Timeout.Infinite", StringSplitOptions.None).Length.Should().Be(2, "one disarm");
    }

    [Fact]
    public void The_timer_callback_re_arms_when_early_and_ignores_a_disarmed_edge()
    {
        var generated = TestHelper.GetGeneratedSource<StateMachineGenerator>(WatchdogSource);

        generated.Should().Contain("static s => ((Watchdog)s!).__OnTimer_Working_Timeout(),");
        generated.Should().Contain("if (__due == long.MaxValue || Current != global::MyApp.WdState.Working) return;");
        generated.Should().Contain("_timer_Working_Timeout?.Change(__left, System.Threading.Timeout.Infinite);");
        // The timer is maintained right after the CAS succeeded, before the hooks run.
        generated.IndexOf("SyncTimer_Working_Timeout();", StringComparison.Ordinal)
            .Should().BePositive()
            .And.BeLessThan(generated.IndexOf("OnExit(current, trigger);", StringComparison.Ordinal));
    }
}
