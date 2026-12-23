using Ai_Shop.APIs.Dtos;
using Ai_Shop.APIs.Errors;
using Ai_Shop.Core.Entities;
using Ai_Shop.Core.Entities.Order_Aggregate;
using Ai_Shop.Core.Services.contract;
using Ai_Shop.Service;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Stripe;
using static StackExchange.Redis.Role;

namespace Ai_Shop.APIs.Controllers
{

    public class PaymentController : APIBaseController
    {
        private readonly IPaymentService _paymentService;
        private readonly IMapper _mapper;
        private readonly ILogger<PaymentController> _logger;
        private const string _whSercert = "whsec_06444df8f7e1140dda64eaff27bca6eb92d23db04766eb35958788a2969a96a0";

        public PaymentController(IPaymentService paymentService, IMapper mapper, ILogger<PaymentController> logger)
        {
            _paymentService = paymentService;
            _mapper = mapper;
            _logger = logger;
        }

        [ProducesResponseType(typeof(CustomerBasketDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
        [HttpPost("{basketId}")]//api/Payment/basketId
        public async Task<ActionResult<CustomerBasketDto>> CreateOrUpdatePaymentIntent(string basketId)
        {
            var basket = await _paymentService.CreateOrUpdatePaymentIntent(basketId);
            if (basket is null) return BadRequest(new ApiResponse(400, "A Problem With Your Basket"));

            var mappedbasket = _mapper.Map<CustomerBasket, CustomerBasketDto>(basket);

            return Ok(mappedbasket);

        }


        [HttpPost("webhook")]//api/Payment/webhook
        public async Task<IActionResult> StripeWebhook()
        {
            var json = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync();
            
                var stripeEvent = EventUtility.ConstructEvent(json,
                    Request.Headers["Stripe-Signature"], _whSercert);

                var paymentIntent = (PaymentIntent)stripeEvent.Data.Object;

                Order order;

                switch (stripeEvent.Type)
                {
                    case Events.PaymentIntentSucceeded:
                        order = await _paymentService.UpdatePaymentIntentToSucceedOrFaild(paymentIntent.Id , true);
                        _logger.LogInformation("Payment is Successed :)", paymentIntent.Id);
                        break;
                    case 
                        Events.PaymentIntentPaymentFailed:
                        order = await _paymentService.UpdatePaymentIntentToSucceedOrFaild(paymentIntent.Id, false);
                        _logger.LogInformation("Payment is Faild :( ", paymentIntent.Id);
                        break;

                }

                return Ok();
            
        
        }
    }
}
