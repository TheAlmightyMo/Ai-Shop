using Ai_Shop.APIs.Dtos;
using Ai_Shop.APIs.Errors;
using Ai_Shop.Core.Entities.Order_Aggregate;
using Ai_Shop.Core.Entities.Product_Aggregate;
using Ai_Shop.Core.Services.contract;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Security.Claims;


namespace Ai_Shop.APIs.Controllers
{
    [Authorize]
    public class OrdersController : APIBaseController
    {
        public readonly IOrderService _orderService;
        private readonly IMapper _mapper;
        #region Constructor
        public OrdersController(
            IOrderService orderService ,
            IMapper mapper)
        {
            _orderService = orderService;
            _mapper = mapper;
        }
        
        [ProducesResponseType(typeof(Order),StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse),StatusCodes.Status400BadRequest)]
        [HttpPost] //POST: /api/Orders
        public async Task<ActionResult<OrderToReturnDto>> CreateOrder(OrderDto orderDto)
        {
            var buyerEmail = User.FindFirstValue(ClaimTypes.Email);
            var address = _mapper.Map<AddressDto, Address>(orderDto.shippingAddress);

            var order = await _orderService.CreateOrderAsync(buyerEmail, orderDto.basketId, orderDto.deliveryMethodId, address);

            if(order == null )
            {
                return BadRequest(new ApiResponse(400));
            }
            var mappedOrder = _mapper.Map<Order,OrderToReturnDto>(order);

            return Ok(mappedOrder); 
        }
        #endregion
        #region EditOrder
        [ProducesResponseType(typeof(OrderToReturnDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
        [HttpPut("{orderId}")] // PUT: /api/orders/{orderId}
        public async Task<ActionResult<OrderToReturnDto>> EditOrder(int orderId, OrderDto orderDto)
        {
            var buyerEmail = User.FindFirstValue(ClaimTypes.Email);
            var address = _mapper.Map<AddressDto, Address>(orderDto.shippingAddress);

            var updatedOrder = await _orderService.EditOrderAsync(orderId, buyerEmail, orderDto.basketId, orderDto.deliveryMethodId, address);

            if (updatedOrder == null)
            {
                return NotFound(new ApiResponse(404, "Order not found or update failed"));
            }

            var mappedOrder = _mapper.Map<Order, OrderToReturnDto>(updatedOrder);

            return Ok(mappedOrder);
        }

        #endregion

        #region DeleteOrder
        [ProducesResponseType(typeof(void), StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
        [HttpDelete("{orderId}")] // DELETE: /api/orders/{orderId}
        public async Task<ActionResult> DeleteOrder(int orderId)
        {
            var result = await _orderService.DeleteOrderAsync(orderId);

            if (!result)
            {
                return NotFound(new ApiResponse(404, "Order not found or deletion failed"));
            }

            return NoContent();
        }

        #endregion

        #region Get Orders For User

        [HttpGet] // GET: api/Orders
        public async Task<ActionResult<IReadOnlyList<OrderToReturnDto>>> GetOrdersForUser()
         {
            var buyerEmail = User.FindFirstValue(ClaimTypes.Email);
            var orders = await _orderService.GetOrdersForUserAsync(buyerEmail);
            return Ok(_mapper.Map<IReadOnlyList<Order>, IReadOnlyList<OrderToReturnDto>>(orders));
        }
        #endregion

        #region Get Order For User

        [ProducesResponseType(typeof(OrderToReturnDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
        [HttpGet("{id}")] // GET: /api/orders/id
        public async Task<ActionResult<OrderToReturnDto>> GetOrderForUser(int id )
        {
            var buyerEmail = User.FindFirstValue(ClaimTypes.Email);
            var order = await _orderService.GetOrderByIdForUserAsync(buyerEmail, id);

            if (order == null) return NotFound(new ApiResponse(404));

            return Ok(_mapper.Map<OrderToReturnDto>(order));
        }
        #endregion

        #region Get All Delivery Methods
        [HttpGet("deliveryMethods")]
        public async Task<ActionResult<IReadOnlyList<DeliveryMethod>>> GetDeliveryMethods()
        {
            var deliveryMethods = await _orderService.GetDeliveryMethodsAsync();

            return Ok(deliveryMethods);
        }
        #endregion

        #region GetAllOrders

        [HttpGet("All")]
        public async Task<ActionResult<IReadOnlyList<OrderToReturnDto>>> GetOrders()
        {
            var Orders = await _orderService.GetOrders();

            return Ok(_mapper.Map<IReadOnlyList<Order>, IReadOnlyList<OrderToReturnDto>>(Orders));
        }
        #endregion

        
    }
}
