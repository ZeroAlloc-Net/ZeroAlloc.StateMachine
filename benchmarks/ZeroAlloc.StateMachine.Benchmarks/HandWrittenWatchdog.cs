using System;
using System.Threading;

namespace ZeroAlloc.StateMachine.Benchmarks;

/// <summary>
/// The baseline for BenchWatchdog: a compare-and-swap loop plus exactly one Timer.Change per
/// arm, so a heartbeat costs one Change. It has no stale-callback check, which the generated
/// machine adds.
/// </summary>
public sealed class HandWrittenWatchdog : IDisposable
{
    private const int DueMs = 600_000;

    private long _state = (long)WdState.Idle;
    private Timer? _timer;

    public WdState Current => (WdState)Volatile.Read(ref _state);

    public bool TryFire(WdTrigger trigger)
    {
        while (true)
        {
            var current = (WdState)Volatile.Read(ref _state);
            WdState next;
            if (current == WdState.Idle && trigger == WdTrigger.Start)
                next = WdState.Working;
            else if (current == WdState.Working && trigger == WdTrigger.Heartbeat)
                next = WdState.Working;
            else if (current == WdState.Working && trigger == WdTrigger.Timeout)
                next = WdState.Dead;
            else
                return false;

            if (Interlocked.CompareExchange(ref _state, (long)next, (long)current) != (long)current)
                continue;

            if (next == WdState.Working)
            {
                var timer = _timer;
                if (timer is null)
                {
                    var created = new Timer(static s => ((HandWrittenWatchdog)s!).TryFire(WdTrigger.Timeout),
                        this, Timeout.Infinite, Timeout.Infinite);
                    timer = Interlocked.CompareExchange(ref _timer, created, null) ?? created;
                    if (!ReferenceEquals(timer, created)) created.Dispose();
                }

                timer.Change(DueMs, Timeout.Infinite);
            }
            else if (current == WdState.Working)
            {
                _timer?.Change(Timeout.Infinite, Timeout.Infinite);
            }

            return true;
        }
    }

    public void Dispose() => _timer?.Dispose();
}
