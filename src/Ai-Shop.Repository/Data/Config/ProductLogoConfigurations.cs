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
    public class ProductLogoConfigurations : IEntityTypeConfiguration<ProductLogo>
    {
        public void Configure(EntityTypeBuilder<ProductLogo> builder)
        {
            builder.HasKey(PL => new { PL.ProductId, PL.LogoId });
        }
    }
}
