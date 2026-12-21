using System.Threading;

namespace ZeroAlloc.StateMachine.Benchmarks;

/// <summary>The baseline for CircuitBreakerFsm: a hand-written compare-and-swap loop over a long.</summary>
public sealed class HandWrittenCircuitBreaker
{
    private long _state = (long)CbState.Closed;

    public CbState Current => (CbState)Volatile.Read(ref _state);

    public bool TryFire(CbTrigger trigger)
    {
        while (true)
        {
            var current = (CbState)Volatile.Read(ref _state);
            CbState next;
            if (current == CbState.Closed && trigger == CbTrigger.Trip)
                next = CbState.Open;
            else if (current == CbState.Open && trigger == CbTrigger.Probe)
                next = CbState.HalfOpen;
            else if (current == CbState.HalfOpen && trigger == CbTrigger.Reset)
                next = CbState.Closed;
            else
                return false;

            if (Interlocked.CompareExchange(ref _state, (long)next, (long)current) == (long)current)
                return true;
        }
    }
}
