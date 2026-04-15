namespace WebStore.Models;

public class OrderItems
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int ProductId { get; set; }
    public int Amount { get; set; }
    public List<Product> Products { get; set; }
    
    
    
    

}