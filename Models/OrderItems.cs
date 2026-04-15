namespace WebStore.Models;

public class OrderItems
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public Order order { get; set; }
    public int ProductId { get; set; }
    public Product Product { get; set; }
    public decimal Amount { get; set; }
    
    
    

}