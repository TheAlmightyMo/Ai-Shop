using Ai_Shop.APIs.Dtos;
using Ai_Shop.Core.Entities.Product_Aggregate;
using AutoMapper;

namespace Ai_Shop.APIs.Helpers
{
    public class LogoPictureUrlResolver:IValueResolver<Logo,LogoToReturnDto,string>
    {
        private readonly IConfiguration _configuration;

        public LogoPictureUrlResolver(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string Resolve(Logo source, LogoToReturnDto destination, string destMember, ResolutionContext context)
        {
            if (!string.IsNullOrEmpty(source.PictureUrl))
            {
                return $"{_configuration["ApiBaseUrl"]}/{source.PictureUrl}";
            }
            return string.Empty;
        }
    }
}
