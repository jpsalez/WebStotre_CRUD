using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebStore.Models;

namespace WebStore.Mappings;

public class OrderMap : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
      builder.ToTable("Order");
      
      builder.HasKey(x => x.Id);

      builder.Property(x => x.Id).ValueGeneratedOnAdd().UseIdentityColumn().HasColumnName("Id").IsRequired();


      builder.HasMany(o => o.OerderItems).WithOne(o => o.order)
          .HasForeignKey(o => o.OrderId)
          .HasConstraintName("FK_Order_Orders")
          .OnDelete(DeleteBehavior.Cascade);

      
      builder.Property(x => x.OrderDate).HasColumnType("SMALLDATETIME").HasColumnName("OrderDate").HasDefaultValueSql("GETDATE()").ValueGeneratedOnAdd().IsRequired();
      
      
      
      builder.Property(o => o.TotalPrice).HasColumnName("TotalPrice").HasDefaultValue(0).HasColumnType("Decimal").IsRequired();
      
      
      
      
      
      



    }
}