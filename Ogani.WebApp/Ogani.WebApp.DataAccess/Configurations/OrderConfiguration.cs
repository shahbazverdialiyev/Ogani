using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ogani.WebApp.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ogani.WebApp.DataAccess.Configurations
{
    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.Property(o => o.FullName).HasMaxLength(100).IsRequired();
            builder.Property(o => o.Phone).HasMaxLength(20).IsRequired();
            builder.Property(o => o.Email).HasMaxLength(256).IsRequired();
            builder.Property(o => o.Country).HasMaxLength(100).IsRequired();
            builder.Property(o => o.Address).HasMaxLength(300).IsRequired();
            builder.Property(o => o.ZipCode).HasMaxLength(20).IsRequired();
            builder.Property(o => o.Note).HasMaxLength(500);
            builder.Property(o => o.TotalAmount).HasPrecision(18, 2);

            builder.HasIndex(o => o.UserId);

            builder.HasOne(o => o.User)
                .WithMany()
                .HasForeignKey(o => o.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(o => o.Items)
                .WithOne(i => i.Order)
                .HasForeignKey(i => i.OrderId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
