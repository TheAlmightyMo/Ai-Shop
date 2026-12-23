using Ai_Shop.APIs.Dtos;
using UserAddress = Ai_Shop.Core.Entities.Identity.Address;
using OrderAddress = Ai_Shop.Core.Entities.Order_Aggregate.Address;
using Ai_Shop.Core.Entities;
using Ai_Shop.Core.Entities.Order_Aggregate;
using Ai_Shop.Core.Entities.Identity;
using Ai_Shop.Core.Entities.Product_Aggregate;
using AutoMapper;
using Type = Ai_Shop.Core.Entities.Product_Aggregate.Type;

namespace Ai_Shop.APIs.Helpers
{
    public class MappingProfiles :Profile
    {
      
        //Constructor must be paramterless 
        public MappingProfiles()
        {

            CreateMap<Product, ProductToReturnDto>()
                .ForMember(d => d.Type, O => O.MapFrom(s => s.Type.Name))
               .ForMember(d =>d.ProductColor ,o =>o.MapFrom(s =>s.ProductColors))
               .ForMember(d =>d.ProductSize ,o=>o.MapFrom(s =>s.ProductSizes))
               .ForMember(d =>d.ProductPictures ,o=>o.MapFrom<ProductPictureUrlResolver>())

                ;
        


            CreateMap<ProductColor, ProductColorDto>()
                .ForMember(d=>d.colorname, o =>o.MapFrom(s =>s.Color.Name))
                .ForMember(d=>d.ColorId,o =>o.MapFrom(s =>s.ColorId));
            CreateMap<ProductSize, ProductSizeDto>()
                   .ForMember(d => d.sizename, o => o.MapFrom(s => s.Size.Name))
                .ForMember(d => d.SizeId, o => o.MapFrom(s => s.SizeId));
            ;

            CreateMap<Type, TypeToReturnDto>();

            CreateMap<Logo, LogoToReturnDto>()
                .ForMember(d =>d.PictureUrl ,o => o.MapFrom<LogoPictureUrlResolver>());

            CreateMap<AddressDto ,OrderAddress>().ReverseMap();

            CreateMap<UserAddress ,AddressDto>().ReverseMap();
          
            CreateMap<Order ,OrderToReturnDto>()
                .ForMember(d =>d.DeliveryMethod ,O =>O.MapFrom(s =>s.DeliveryMethod.ShortName))
                .ForMember(d =>d.DeliveryMethodCost ,O =>O.MapFrom(s =>s.DeliveryMethod.Cost))
                ;

            CreateMap<OrderItem, OrderItemDto>()
                .ForMember(d =>d.ProductId , o=> o.MapFrom(s => s.Product.ProductId))
                .ForMember(d =>d.ProductName, o=> o.MapFrom(s => s.Product.Name))
                .ForMember(d =>d.ProductSize, o=> o.MapFrom(s => s.Product.Size))
                .ForMember(d =>d.ProductColor, o=> o.MapFrom(s => s.Product.Color))
                ;

            CreateMap<Picture, PictureDto>()
                .ForMember(p =>p.PictureId ,o=> o.MapFrom(s =>s.Id))
                .ForMember(p =>p.PictureUrl ,o=> o.MapFrom<OrderPictureUrlResolver>());

            CreateMap<CustomerBasketDto, CustomerBasket>().ReverseMap();
            CreateMap<BasketItemDto, BasketItem>().ReverseMap();

            CreateMap<Review, ReviewToReturnDto>().
                ForMember(d =>d.Comments ,o => o.MapFrom(s =>s.Comments.Select(c=>c.CommentText)))
                .ForMember(d =>d.UserEmail ,o => o.MapFrom(s =>s.User.Email));
        }
    }
}
