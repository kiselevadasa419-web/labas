public class Order
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public DateTime OrderDate { get; set; }
    
    public Order(int id, int userId, int productId, int quantity, DateTime orderDate)
    {
        Id = id;
        UserId = userId;
        ProductId = productId;
        Quantity = quantity;
        OrderDate = orderDate;
    }
}