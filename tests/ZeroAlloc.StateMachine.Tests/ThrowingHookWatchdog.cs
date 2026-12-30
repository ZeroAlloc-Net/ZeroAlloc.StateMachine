namespace ZeroAlloc.StateMachine.Tests;

/// <summary>A timed machine whose OnEnterWorking hook can be made to throw, for the hook-failure tests.</summary>
[StateMachine(InitialState = nameof(WdState.Idle), Concurrent = true)]
[Terminal<WdState>(State = WdState.Dead)]
[Transition<WdState, WdTrigger>(From = WdState.Idle,    On = WdTrigger.Start,     To = WdState.Working)]
[Transition<WdState, WdTrigger>(From = WdState.Working, On = WdTrigger.Heartbeat, To = WdState.Working)]
[Transition<WdState, WdTrigger>(From = WdState.Working, On = WdTrigger.Timeout,   To = WdState.Dead, AfterMs = 300)]
public partial class ThrowingHookWatchdog
{
    public bool ThrowOnEnter { get; set; }

    partial void OnEnterWorking(WdState from)
    {
        if (ThrowOnEnter) throw new InvalidOperationException("hook failed");
    }
}
