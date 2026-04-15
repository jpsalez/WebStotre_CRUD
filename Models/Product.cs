namespace WebStore.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public decimal Price { get; set; }
    public int orderId { get; set; }
    public int quantity { get; set; }
    public List<OrderItems> orderItems { get; set; }
    
    
    
}