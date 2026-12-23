using Ai_Shop.APIs.Errors;
using Ai_Shop.APIs.Helpers;
using Ai_Shop.Core;
using Ai_Shop.Core.Repositories.contract;
using Ai_Shop.Core.Services.contract;
using Ai_Shop.Repository;
using Ai_Shop.Service;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json.Serialization;

namespace Ai_Shop.APIs.Extentions
{
    public static class ApplicationServiceExtentions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection Services)
        {
            
            Services.AddSingleton(typeof(IResponseCashService), typeof(ResposneCashService));

            Services.AddScoped(typeof(IOrderService), typeof(OrderService));
            Services.AddScoped(typeof(ILogoService), typeof(LogoService));

            Services.AddScoped(typeof(IProductService), typeof(ProductService));

            Services.AddScoped(typeof(IUnitOfWork) ,typeof(UnitOfWork));
            
            Services.AddScoped(typeof(IBasketRepository), typeof(BasketRepository));

            Services.AddScoped(typeof(IWishlistRepository), typeof(WishlistRepository));

            Services.AddScoped(typeof(IPaymentService), typeof(PaymentService));

            Services.AddAutoMapper(typeof(MappingProfiles));

            //Services.AddScoped(typeof(IProductRepository ) ,typeof(ProductRepository));
            #region  handle BadRequestId ValidationError
            Services.Configure<ApiBehaviorOptions>(option =>
           {
               option.InvalidModelStateResponseFactory = (actionContext =>
               {  //  ModelState => Dic of key value Pair
                   var errors = actionContext.ModelState.Where(E => E.Value.Errors.Count() > 0) // Num of Errors
                                                        .SelectMany(E => E.Value.Errors) //Id of error
                                                        .Select(E => E.ErrorMessage) //message of error
                                                        .ToArray(); //cinvert to array
                   var ValidationErorrRespons = new ApiValidationResponse()
                   {
                       Errors = errors
                   };
                   return new BadRequestObjectResult(ValidationErorrRespons);
               });
           });
            #endregion

            Services.AddControllersWithViews()
                .AddJsonOptions(
                x => x.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);
            return Services;
        }
          
    }
}

//builder.Services.AddControllersWithViews()
//                .AddJsonOptions(x => x.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);