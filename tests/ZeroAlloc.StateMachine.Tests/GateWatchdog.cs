namespace ZeroAlloc.StateMachine.Tests;

// Fixture for the exact allocation gates in AllocationTests. The timed edge uses a due time far
// beyond any test run, so a timer never fires while a gate is measuring.

/// <summary>A concurrent machine with one timed edge, for the timed gates.</summary>
[StateMachine(InitialState = nameof(WdState.Idle), Concurrent = true)]
[Terminal<WdState>(State = WdState.Dead)]
[Transition<WdState, WdTrigger>(From = WdState.Idle,    On = WdTrigger.Start,     To = WdState.Working)]
[Transition<WdState, WdTrigger>(From = WdState.Working, On = WdTrigger.Heartbeat, To = WdState.Working)]
[Transition<WdState, WdTrigger>(From = WdState.Working, On = WdTrigger.Timeout,   To = WdState.Dead, AfterMs = 600_000)]
public partial class GateWatchdog { }
