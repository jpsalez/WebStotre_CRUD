using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebStore.Models;

namespace WebStore.Mappings;

public class ClientMap : IEntityTypeConfiguration<Client>
{
    public void Configure(EntityTypeBuilder<Client> builder)
    {
        builder.ToTable("Client");


        builder.HasKey(c => c.Id);


        builder.Property(c => c.Id).HasColumnName("Id")
            .ValueGeneratedOnAdd().UseIdentityColumn();
        
        
        builder.HasMany(c => c.Orders).WithOne( c => c.client)
            .HasForeignKey(c => c.ClientId)
            .HasConstraintName("FK_client_orders")
            .OnDelete(DeleteBehavior.Cascade);;
        
        
        builder.Property(c => c.Name).HasColumnName("Name").HasMaxLength(100).HasColumnType("varchar").IsRequired();
        
        
        builder.Property(c => c.age).HasColumnName("Age").IsRequired().HasColumnType("int");
        
        
        

    }
}