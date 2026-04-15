using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebStore.Models;

namespace WebStore.Mappings;

public class OrderItemsMap : IEntityTypeConfiguration<OrderItems>
{
    public void Configure(EntityTypeBuilder<OrderItems> builder)
    {
        builder.ToTable("OrderItems");


        builder.HasKey(o => o.Id);


        builder.Property(o => o.Id).HasColumnName("Id")
            .ValueGeneratedOnAdd().UseIdentityColumn();


        builder.HasOne( o => o.Product)
            .WithMany(o => o.orderItems)
            .HasForeignKey(o => o.ProductId)
            .OnDelete(DeleteBehavior.Cascade);


        builder.Property(o => o.Amount).HasColumnName("Amount").HasColumnType("Decimal").HasDefaultValue(0);




    }
}