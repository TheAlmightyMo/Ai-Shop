using Ai_Shop.APIs.Dtos;
using Ai_Shop.APIs.Errors;
using Ai_Shop.Core.Entities;
using Ai_Shop.Core.Repositories.contract;
using Ai_Shop.Repository;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ai_Shop.APIs.Controllers
{

    public class BasketsController : APIBaseController
    {
        private readonly IBasketRepository _basketRepository;
        private readonly IMapper _mapper;

        public BasketsController(IBasketRepository basketRepository, IMapper mapper)
        {
            _basketRepository = basketRepository;
            _mapper = mapper;
        }
        //get
        [HttpGet("{id}")]
        public async Task<ActionResult<CustomerBasket>> GetCustomerBasket(string BasketId)
        {
            var Basket = await _basketRepository.GetBasketAsync(BasketId);
            return Basket is null ? new CustomerBasket(BasketId) : Basket;

        }
        //Update
        [HttpPost]
        public async Task<ActionResult<CustomerBasketDto>> UpdateBasket(CustomerBasketDto Basket)
        {
            var mappedBasket = _mapper.Map<CustomerBasketDto, CustomerBasket>(Basket);
            var CreatedOrUpdated = await _basketRepository.UpdateBasketAsync(mappedBasket);
            if (CreatedOrUpdated is null) return BadRequest(new ApiResponse(400));
            return Ok(CreatedOrUpdated);
        }
        //delete
        [HttpDelete]
        public async Task<ActionResult<bool>> DeleteBasket(string BasketId)
        {
            return await _basketRepository.DeleteBasketAsync(BasketId);
        }
        //DeleteItem
        [HttpDelete("{basketId}/items/{itemId}")]
        public async Task<ActionResult<bool>> DeleteBasketItem(string basketId, int itemId)
        {
            var success = await _basketRepository.DeleteItemAsync(basketId, itemId);

            if (success)
            {
                return Ok(true);
            }
            else
            {
                return BadRequest(new ApiResponse(400, "Bad Request. The item ID is not valid."));
            }
        }
    }
}
