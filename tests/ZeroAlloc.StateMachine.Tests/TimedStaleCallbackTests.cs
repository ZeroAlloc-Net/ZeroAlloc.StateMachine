using System.Reflection;

namespace ZeroAlloc.StateMachine.Tests;

// System.Threading.Timer.Change does not cancel a callback that is already queued to the thread
// pool: TimerQueue.FireNextTimers unlinks the timer and queues it, and TimerQueueTimer.Fire only
// checks whether the timer was disposed. So a timeout callback queued just before a heartbeat can
// run after the heartbeat re-armed the timer. These tests run that stale callback directly, which
// is deterministic where racing the real timer is not.
public class TimedStaleCallbackTests
{
    private static void RunTimerCallback(object machine, string edge)
    {
        var callback = machine.GetType().GetMethod("__OnTimer_" + edge, BindingFlags.Instance | BindingFlags.NonPublic);
        callback.Should().NotBeNull("the generated timer callback for " + edge);
        callback!.Invoke(machine, null);
    }

    [Fact]
    public void Stale_timeout_callback_after_a_heartbeat_does_not_fire()
    {
        using var w = new GateWatchdog();
        w.TryFire(WdTrigger.Start).Should().BeTrue();
        w.TryFire(WdTrigger.Heartbeat).Should().BeTrue();   // re-arms: the timeout is now 600 s away

        RunTimerCallback(w, "Working_Timeout");              // the callback queued before the heartbeat

        w.Current.Should().Be(WdState.Working);
    }

    [Fact]
    public void Stale_timeout_callback_after_leaving_and_reentering_the_state_does_not_fire()
    {
        using var w = new GateWatchdog();
        w.TryFire(WdTrigger.Start);
        w.Reset();                                           // disarms
        w.TryFire(WdTrigger.Start);                          // arms again, 600 s away

        RunTimerCallback(w, "Working_Timeout");

        w.Current.Should().Be(WdState.Working);
    }

    [Fact]
    public void Timeout_callback_fires_once_the_due_time_has_passed()
    {
        using var w = new Watchdog();   // 500 ms
        w.TryFire(WdTrigger.Start).Should().BeTrue();
        Thread.Sleep(700);              // the real timer has fired by now and moved the machine on

        w.Current.Should().Be(WdState.Dead);
    }

    [Fact]
    public void Group_part_stale_timeout_callback_after_re_entry_does_not_fire()
    {
        using var g = new GateGroup();
        g.TryFireOp(OpT.Start).Should().BeTrue();
        g.TryFireOp(OpT.Stop).Should().BeTrue();
        g.TryFireOp(OpT.Start).Should().BeTrue();            // arms again, 600 s away

        RunTimerCallback(g, "Op_Running_Fault");

        g.OpCurrent.Should().Be(OpS.Running);
    }

    [Fact]
    public async Task Heartbeats_keep_the_machine_alive_and_it_times_out_after_the_last_one()
    {
        using var w = new Watchdog();   // 500 ms
        w.TryFire(WdTrigger.Start).Should().BeTrue();
        for (var i = 0; i < 8; i++)     // 800 ms in total, longer than one timeout
        {
            await Task.Delay(100);
            w.TryFire(WdTrigger.Heartbeat).Should().BeTrue();
            w.Current.Should().Be(WdState.Working);
        }

        await Task.Delay(1500);

        w.Current.Should().Be(WdState.Dead);
    }
}
