using System.Runtime.InteropServices.JavaScript;

namespace WebStore.Models;

public class Client
{
    public int Id { get; set; }
    public string Name { get; set; } 
    public int age
    {
        get;
        set
        {
            if (age < 18)
            {
                throw new Exception("Client's age must be greater than 18");
            }
            age = value;
        }
    }
    public List<Order> Orders { get; set; }
    
    
    
    





}