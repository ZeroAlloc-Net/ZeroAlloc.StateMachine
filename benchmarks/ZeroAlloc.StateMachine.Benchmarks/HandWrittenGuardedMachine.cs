namespace ZeroAlloc.StateMachine.Benchmarks;

/// <summary>The baseline for GuardedMachine: one guarded edge as an if inside a switch.</summary>
public sealed class HandWrittenGuardedMachine
{
    private GuardedState _state = GuardedState.Idle;
    private bool _allow;

    public GuardedState Current => _state;

    public void SetAllow(bool value) => _allow = value;

    public bool TryFire(GuardedTrigger trigger)
    {
        if (_state == GuardedState.Idle && trigger == GuardedTrigger.Start && _allow)
        {
            _state = GuardedState.Active;
            return true;
        }

        return false;
    }

    public void Reset() => _state = GuardedState.Idle;
}
