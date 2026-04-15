using Microsoft.EntityFrameworkCore;

namespace WebStore.Data;

public class DataContext  : DbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer();

    override protected void OnModelCreating(ModelBuilder modelBuilder)
    {
        
    }
    
}