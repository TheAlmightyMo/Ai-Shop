using Ai_Shop.Core;
using Ai_Shop.Core.Entities;
using Ai_Shop.Core.Entities.Order_Aggregate;
using Ai_Shop.Core.Entities.Product_Aggregate;
using Ai_Shop.Core.Repositories.contract;
using Ai_Shop.Core.Services.contract;
using Ai_Shop.Core.Specifications.Order_Specs;
using Ai_Shop.Core.Specifications.Product_Specifications;
using Microsoft.Extensions.Configuration;
using Stripe;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Product = Ai_Shop.Core.Entities.Product;

namespace Ai_Shop.Service
{
    public class PaymentService : IPaymentService
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IConfiguration _configuration;
        private readonly IBasketRepository _basketRepo;

        public PaymentService(IUnitOfWork _unitOfWork,
                              IConfiguration configuration,
                              IBasketRepository basketRepo)
        {
            unitOfWork = _unitOfWork;
            _configuration = configuration;
            _basketRepo = basketRepo;
        }

        public async Task<CustomerBasket?> CreateOrUpdatePaymentIntent(string basketId)
        {
            //Api Key = SecretKey
            StripeConfiguration.ApiKey = _configuration["StripeSettings:SecretKey"];

            var basket = await _basketRepo.GetBasketAsync(basketId);

            if (basket is null) return null; // check if basket exist

            var shippingPrice = 0m;

            if (basket.DeliveryMethodId.HasValue)
            {
                var deliveryMethod = await unitOfWork.Repository<DeliveryMethod>().GetbyIdAsync(basket.DeliveryMethodId.Value);

                shippingPrice = deliveryMethod.Cost;
                basket.ShippingCost = deliveryMethod.Cost; // ShippingCost in basket
            }

            //if basket is not null => get Items from basket
            if (basket?.Items?.Count > 0)
            {
                foreach (var item in basket.Items)
                {
                    var product = await unitOfWork.ProductsRepository.GetbyIdAsync(item.Id);
                    if (item.Price != product.Price)
                        item.Price = product.Price;
                }
            }


            var paymentIntentService = new PaymentIntentService();

            PaymentIntent paymentIntent;

            if (string.IsNullOrEmpty(basket.PaymentIntentId))//Create Payment Intent
            {
                var createOptions = new PaymentIntentCreateOptions()
                {
                    Amount = (long)basket.Items.Sum(item => item.Price * item.Quantity * 100) + (long)(shippingPrice * 100),
                    Currency = "usd",
                    PaymentMethodTypes = new List<string>() {"card"}
                };
                paymentIntent = await paymentIntentService.CreateAsync(createOptions);// integrate with Stripe

                basket.PaymentIntentId = paymentIntent.Id;
                basket.ClilentSecret = paymentIntent.ClientSecret;

            }

            else // Update Exsiting Payment Intent
            {
                var UpdateOptions = new PaymentIntentUpdateOptions()
                {
                    Amount = (long)basket.Items.Sum(item => item.Price * item.Quantity * 100) + (long)(shippingPrice * 100),
                };
                await paymentIntentService.UpdateAsync(basket.PaymentIntentId, UpdateOptions);
            }

            await _basketRepo.UpdateBasketAsync(basket);

            return basket;

        }


        public async Task<Order> UpdatePaymentIntentToSucceedOrFaild(string paymentIntentId, bool isSucceeded)
        {
            var spec = new OrderWithPaymentIntentSpec(paymentIntentId);
            var order = await unitOfWork.Repository<Order>().GetWithSpecAsync(spec);

            if (isSucceeded)
                order.Status = OrderStatus.PaymentSucceeded;
            else
                order.Status = OrderStatus.PaymentFailed;

             unitOfWork.Repository<Order>().UpdateAsync(order);

            await unitOfWork.CompleteAsync();

            return order;
        }
    }
}
