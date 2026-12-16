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

    [Fact]
    public async Task A_heartbeat_whose_hook_throws_still_keeps_the_timeout_armed()
    {
        // The re-arm happens right after the CAS, before the hooks. If it came after them, a throwing
        // hook would leave the old callback to run, see a later due time and return, with nothing
        // armed to take its place.
        using var w = new ThrowingHookWatchdog();   // 300 ms
        w.TryFire(WdTrigger.Start).Should().BeTrue();
        await Task.Delay(100);

        w.ThrowOnEnter = true;
        var heartbeat = () => w.TryFire(WdTrigger.Heartbeat);
        heartbeat.Should().Throw<InvalidOperationException>();

        await Task.Delay(1000);
        w.Current.Should().Be(WdState.Dead);
    }

    [Fact]
    public void Timer_maintenance_follows_the_state_and_not_the_transition_that_ran_it()
    {
        // Two transitions that commit in one order may run their timer maintenance in the other. The
        // maintenance reads the state under a lock, so a late one cannot undo a newer transition.
        var due = typeof(FlapMachine).GetField("_due_Running_Fault", BindingFlags.Instance | BindingFlags.NonPublic)!;
        var sync = typeof(FlapMachine).GetMethod("SyncTimer_Running_Fault", BindingFlags.Instance | BindingFlags.NonPublic);
        sync.Should().NotBeNull("the generated SyncTimer method");
        using var m = new FlapMachine();

        m.TryFire(OpT.Start);                                   // Running, armed
        sync!.Invoke(m, null);                                  // the maintenance of an exit that was slow to run
        ((long)due.GetValue(m)!).Should().NotBe(long.MaxValue);

        m.TryFire(OpT.Stop);                                    // Idle, disarmed
        sync.Invoke(m, null);                                   // the maintenance of an entry that was slow to run
        ((long)due.GetValue(m)!).Should().Be(long.MaxValue);
    }

    [Fact]
    public async Task A_callback_that_arrives_before_the_due_time_re_arms_instead_of_losing_the_timeout()
    {
        // If the clock the callback reads is ahead of the timer's, a genuine callback can arrive a
        // little early. Moving the due time 150 ms later makes the real 500 ms timer early.
        using var w = new Watchdog();   // 500 ms
        w.TryFire(WdTrigger.Start).Should().BeTrue();
        var due = typeof(Watchdog).GetField("_due_Working_Timeout", BindingFlags.Instance | BindingFlags.NonPublic)!;
        due.SetValue(w, (long)due.GetValue(w)! + 150);

        await Task.Delay(1500);

        w.Current.Should().Be(WdState.Dead);
    }
}
