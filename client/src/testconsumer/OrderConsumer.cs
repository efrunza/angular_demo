public class OrderConsumer
{
    private readonly IOrderRepository _repository;

    public OrderConsumer(IOrderRepository repository)
    {
        _repository = repository;
    }

    public async Task Consume(OrderSubmitted message)
    {
        await _repository.UpdateOrderAsync(message.OrderId);
    }
}