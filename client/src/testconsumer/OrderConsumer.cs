public class OrderConsumer
{
    private readonly IOrderRepository _repository;

    public OrderConsumer(IOrderRepository repository)
    {
        _repository = repository;
    }

    public async Task Consume(OrderSubmitted message)
    {
         // Process the submitted order.
         //This is comment 2
        await _repository.UpdateOrderAsync(message.OrderId);
    }
}