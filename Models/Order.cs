namespace WebStore.Models;

public class Order
{
    public int Id;
    public DateTime OrderDate;
    public decimal TotalPrice;
    public List<Product> Products;
    public Client client;
    public int ClientId;
    
    
    
    
    
}