using Microsoft.EntityFrameworkCore;
using WebStore.Mappings;
using WebStore.Models;

namespace WebStore.Data;

public class DataContext  : DbContext
{
    
    public DbSet<Client> Clients { get; set; }
    public DbSet<Order> Orders { get; set; }
    
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("server=localhost,15433;User Id=SA;PASSWORD=Senha123!;Initial Catalog=webService;Encrypt=True;TrustServerCertificate=True;");
    override protected void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new ClientMap());
        modelBuilder.ApplyConfiguration(new ProductMap());
        modelBuilder.ApplyConfiguration(new OrderMap());
        modelBuilder.ApplyConfiguration(new OrderItemsMap());
    }
    
}