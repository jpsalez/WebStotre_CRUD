using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebStore.Models;

namespace WebStore.Mappings;

public class ProductMap : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Product");
      
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).ValueGeneratedOnAdd().UseIdentityColumn().HasColumnName("Id").IsRequired();
        
        builder.Property(x => x.Name).IsRequired().HasColumnName("Name").HasColumnType("varchar").HasMaxLength(100);
        
        builder.Property(x => x.Price).IsRequired().HasColumnName("Price").HasColumnType("decimal(18,2)");
        
        builder.Property(x => x.Description).HasColumnName("Description").HasColumnType("nvarchar").HasMaxLength(500);
        
        builder.Property(x => x.quantity).HasColumnName("quantity").HasColumnType("int").HasDefaultValue(0);
        
        
        
        
        
        
    }
}