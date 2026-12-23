using Ai_Shop.APIs.Dtos;
using Ai_Shop.Core.Entities;
using AutoMapper;
using AutoMapper.Execution;
using System.Linq;

namespace Ai_Shop.APIs.Helpers
{
    public class ProductPictureUrlResolver : IValueResolver<Product, ProductToReturnDto, ICollection<string>>
    {
        private readonly IConfiguration _configuration;

        public ProductPictureUrlResolver(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public ICollection<string> Resolve(Product source, ProductToReturnDto destination, ICollection<string> destMember, ResolutionContext context)
        {
            if (source.ProdcutPictures == null || !source.ProdcutPictures.Any())
                return new List<string>();

            return source.ProdcutPictures.Select(pp => $"{_configuration["ApiBaseUrl"]}/{pp.PictureURL}").ToList();
        }
    }
}
