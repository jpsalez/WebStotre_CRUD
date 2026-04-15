namespace WebStore.Models;

public class Order
{
    public int Id { get; set; }
    
    public DateTime OrderDate { get; set; }
    
    public decimal TotalPrice { get; set; }
    
    public List<OrderItems> OerderItems { get; set; }
    public Client client { get; set; }
    public int ClientId{ get; set; }
    
    
    
    
    
}