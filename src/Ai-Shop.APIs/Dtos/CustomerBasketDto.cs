using System.ComponentModel.DataAnnotations;

namespace Ai_Shop.APIs.Dtos
{
    public class CustomerBasketDto
    {
        [Required]
        public string Id { get; set; }

        public List<BasketItemDto> Items { get; set; }

        #region Payment Intent
        public string? PaymentIntentId { get; set; }

        public string? ClilentSecret { get; set; }

        public int? DeliveryMethodId { get; set; } // Optional

        public decimal ShippingCost { get; set; }
        #endregion

    }
}
