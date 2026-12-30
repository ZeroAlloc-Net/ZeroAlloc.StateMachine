namespace ZeroAlloc.StateMachine.Benchmarks;

/// <summary>
/// The baseline for OrderMachine: the same three edges as a plain enum and switch, written by hand.
/// A generated machine cannot be faster than this, so the ratio to it is the cost of the generator.
/// </summary>
public sealed class HandWrittenOrderMachine
{
    private OrderState _state = OrderState.Idle;

    public OrderState Current => _state;

    public bool TryFire(OrderTrigger trigger)
    {
        switch (_state)
        {
            case OrderState.Idle when trigger == OrderTrigger.Submit:
                _state = OrderState.Pending;
                return true;
            case OrderState.Pending when trigger == OrderTrigger.Pay:
                _state = OrderState.Processing;
                return true;
            case OrderState.Processing when trigger == OrderTrigger.Ship:
                _state = OrderState.Shipped;
                return true;
            default:
                return false;
        }
    }

    public void Reset() => _state = OrderState.Idle;
}
