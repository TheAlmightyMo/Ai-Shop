using Ai_Shop.Core.Entities;
using Ai_Shop.Core.Entities.Product_Aggregate;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ai_Shop.Repository.Data.Config
{
    public class ProdcutConfigurations : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.Property(P => P.Price).HasColumnType("decimal(18,2)");

            builder.Property(P => P.Name).IsRequired();

            builder.Property(P => P.Description).IsRequired();


            builder.Property(P => P.GenderType).IsRequired();

            builder.Property(P => P.GenderType).HasConversion(
                OGenderType => OGenderType.ToString(), //To save Enum Values as string in database 
                OGenderType => (ProductGenderType)Enum.Parse(typeof(ProductGenderType), OGenderType) //To Retrieve as Enum From Database 
                );

            builder.Property(P => P.ProductStatus).HasConversion(
              OStatus => OStatus.ToString(), //To save Enum Values as string in database 
              OStatus => (ProductStatus)Enum.Parse(typeof(ProductStatus), OStatus) //To Retrieve as Enum From Database 
              );

            // RelationShip Between Product and Review ( one to Many) optional from many 
            builder.HasMany(P => P.Reviews)
                .WithOne(R => R.product).OnDelete(DeleteBehavior.Cascade);

            // Configure Relationship between Product and ProductLogo  as not all Product has Logos
            builder.HasMany(P => P.ProductLogos)
               .WithOne(PL => PL.Product)
               ;

            builder.HasOne(P => P.Type)
                .WithMany(T => T.ProductsType)
                .HasForeignKey(P =>P.TypeId)
                .IsRequired(true);
        }
    }
}
