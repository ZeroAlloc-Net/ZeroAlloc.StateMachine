namespace ZeroAlloc.StateMachine.Benchmarks;

/// <summary>
/// A concurrent machine with a timed edge, for the heartbeat rows. The due time is far beyond any
/// benchmark run, so the timer never fires while it is measured.
/// </summary>
[StateMachine(InitialState = nameof(WdState.Idle), Concurrent = true)]
[Terminal<WdState>(State = WdState.Dead)]
[Transition<WdState, WdTrigger>(From = WdState.Idle,    On = WdTrigger.Start,     To = WdState.Working)]
[Transition<WdState, WdTrigger>(From = WdState.Working, On = WdTrigger.Heartbeat, To = WdState.Working)]
[Transition<WdState, WdTrigger>(From = WdState.Working, On = WdTrigger.Timeout,   To = WdState.Dead, AfterMs = 600_000)]
public partial class BenchWatchdog { }
