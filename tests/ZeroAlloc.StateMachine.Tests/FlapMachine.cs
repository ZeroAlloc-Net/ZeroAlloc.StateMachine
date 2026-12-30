namespace ZeroAlloc.StateMachine.Tests;

/// <summary>Enters and leaves a timed state on demand, for the concurrent timer-maintenance stress test.</summary>
[StateMachine(InitialState = nameof(OpS.Idle), Concurrent = true)]
[Transition<OpS, OpT>(From = OpS.Idle,    On = OpT.Start, To = OpS.Running)]
[Transition<OpS, OpT>(From = OpS.Running, On = OpT.Stop,  To = OpS.Idle)]
[Transition<OpS, OpT>(From = OpS.Running, On = OpT.Fault, To = OpS.Faulted, AfterMs = 600_000)]
[Terminal<OpS>(State = OpS.Faulted)]
public partial class FlapMachine { }
