using Ai_Shop.APIs.Errors;
using Ai_Shop.Core.Entities;
using Ai_Shop.Core.Repositories.contract;
using Ai_Shop.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ai_Shop.APIs.Controllers
{
    public class WishlistsController : APIBaseController
    {
        private readonly IWishlistRepository _wishlistRepository;

        public WishlistsController(IWishlistRepository wishlistRepository)
        {
            _wishlistRepository = wishlistRepository;
        }
        //get
        [HttpGet("{id}")]
        public async Task<ActionResult<CustomerWishlist>> GetCustomerWishlist(string WishlistId)
        {
            var Wishlist = await _wishlistRepository.GetWishlistAsync(WishlistId);
            return Wishlist is null ? new CustomerWishlist(WishlistId) : Wishlist;

        }
        [HttpPost]
        public async Task<ActionResult<CustomerWishlist>> UpdateWishlist(CustomerWishlist Wishlist)
        {
            var CreatedOrUpdated = await _wishlistRepository.UpdateWishlistAsync(Wishlist);
            if (CreatedOrUpdated is null) return BadRequest(new ApiResponse(400));
            return Ok(CreatedOrUpdated);
        }
        //delete
        [HttpDelete]
        public async Task<ActionResult<bool>> DeleteWishlist(string WishlistId)
        {
            return await _wishlistRepository.DeleteWishlistAsync(WishlistId);
        }

        //[HttpDelete("{wishlistId}/items/{itemId}")]
        //public async Task<ActionResult<CustomerWishlist>> DeleteWishlistItem(string wishlistId, int itemId)
        //{
        //    var wishlist = await _wishlistRepository.DeleteItemAsync(wishlistId, itemId);

        //    if (wishlist == null)
        //    {
        //        return NotFound();
        //    }

        //    if (wishlist.Items.All(item => item.Id != itemId))
        //    {
        //        return NotFound();
        //    }

        //    return Ok(wishlist);

        //}

        [HttpDelete("{wishlistId}/items/{itemId}")]
        public async Task<ActionResult<CustomerWishlist>> DeleteWishlistItem(string wishlistId, int itemId)
        {
            var (wishlist, itemRemoved) = await _wishlistRepository.DeleteItemAsync(wishlistId, itemId);

            if (wishlist == null || !itemRemoved)
            {
                return NotFound();
            }

            return Ok(wishlist);
        }

        //[HttpDelete("{wishlistId}/items/{itemId}")]
        //public async Task<ActionResult<CustomerWishlist>> DeleteWishlistItem(string wishlistId, int itemId)
        //{
        //    try
        //    {
        //        var wishlist = await _wishlistRepository.DeleteItemAsync(wishlistId, itemId);

        //        if (wishlist == null)
        //        {
        //            return NotFound();
        //        }

        //        return Ok(wishlist);
        //    }
        //    catch (ArgumentException ex)
        //    {
        //        return NotFound(ex.Message);
        //    }
        //}

    }
}
