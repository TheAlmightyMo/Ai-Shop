using Ai_Shop.APIs.Dtos;
using Ai_Shop.Core.Entities.Product_Aggregate;
using AutoMapper;

namespace Ai_Shop.APIs.Helpers
{
    
        public class OrderPictureUrlResolver : IValueResolver<Picture, PictureDto, string>
        {
            private readonly IConfiguration _configuration;

            public OrderPictureUrlResolver(IConfiguration configuration)
            {
                _configuration = configuration;
            }

            public string Resolve(Picture source, PictureDto destination, string destMember, ResolutionContext context)
            {
                if (!string.IsNullOrEmpty(source.PictureURL))
                {
                    return $"{_configuration["ApiBaseUrl"]}/{source.PictureURL}";
                }
                return string.Empty;
            }
        }
    }

