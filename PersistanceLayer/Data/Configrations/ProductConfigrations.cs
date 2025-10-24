using DomainLayer.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace PersistanceLayer.Data.Configrations;

public class ProductConfigrations : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.HasOne(p=>p.ProductBrand).WithMany()
            .HasForeignKey(p=>p.BrandId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasOne(p=>p.ProductType).WithMany()
            .HasForeignKey(p=>p.TypeId) 
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.Property(p=>p.Name).HasColumnType("nvarchar(200)").IsRequired();
        builder.Property(p=>p.Description).HasColumnType("nvarchar(500)").IsRequired();
        builder.Property(p=>p.Price).HasColumnType("decimal(10,2)").IsRequired();
        builder.Property(p=>p.PictureUrl).HasColumnType("nvarchar(500)").IsRequired();
    }
}