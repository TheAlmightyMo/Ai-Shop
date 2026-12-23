using Ai_Shop.Core.Entities.Product_Aggregate;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ai_Shop.Repository.Data.Config
{
    public class LogoConfigurations : IEntityTypeConfiguration<Logo>
    {
        public void Configure(EntityTypeBuilder<Logo> builder)
        {
            builder.Property(L => L.Cost).HasColumnType("decimal(18,2)");
            builder.Property(L => L.Name).IsRequired();

            builder.Property(L =>L.PictureUrl).IsRequired();

            //Configure Relationship between Logo and ProductLogo  
            builder.HasMany(L => L.LogoProducts)
                   .WithOne(PL => PL.Logo).HasForeignKey(PL => PL.LogoId);
                   
        }
    }
}
