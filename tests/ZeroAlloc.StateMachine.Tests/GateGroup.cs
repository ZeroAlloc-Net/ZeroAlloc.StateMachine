namespace ZeroAlloc.StateMachine.Tests;

// Fixture for the exact allocation gates in AllocationTests; its timed edge never fires in a test run.

/// <summary>A group with a timed part and an untimed part, without hooks.</summary>
[StateMachineGroup]
[StateMachinePart<OpS,    OpT>(Name = "Op",   InitialState = OpS.Idle)]
[StateMachinePart<ConnS, ConnT>(Name = "Link", InitialState = ConnS.Disconnected)]
[Transition<OpS, OpT>(From = OpS.Idle,    On = OpT.Start, To = OpS.Running, Part = "Op")]
[Transition<OpS, OpT>(From = OpS.Running, On = OpT.Stop,  To = OpS.Idle,    Part = "Op")]
[Transition<OpS, OpT>(From = OpS.Running, On = OpT.Fault, To = OpS.Faulted, Part = "Op", AfterMs = 600_000)]
[Transition<ConnS, ConnT>(From = ConnS.Disconnected, On = ConnT.Connect,    To = ConnS.Connected,    Part = "Link")]
[Transition<ConnS, ConnT>(From = ConnS.Connected,    On = ConnT.Disconnect, To = ConnS.Disconnected, Part = "Link")]
public partial class GateGroup { }
