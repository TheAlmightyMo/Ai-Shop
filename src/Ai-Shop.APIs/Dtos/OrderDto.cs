using Ai_Shop.Core.Entities.Order_Aggregate;
using System.ComponentModel.DataAnnotations;

namespace Ai_Shop.APIs.Dtos
{
    public class OrderDto
    {
        [Required]

        public string basketId { get; set; }
        [Required]
        public int deliveryMethodId { get; set; }

        [Required]
        public AddressDto shippingAddress { get; set; }
    }
}
