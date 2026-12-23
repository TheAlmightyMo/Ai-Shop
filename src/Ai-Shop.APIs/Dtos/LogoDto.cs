using Ai_Shop.APIs.Helpers;
using System.ComponentModel.DataAnnotations;

namespace Ai_Shop.APIs.Dtos
{
    public class LogoDto
    {
        [Required]
        public string Name { get; set; }
        
        public IFormFile? PictureUrl { get; set; }
        [GreaterThanZeroDecimal(ErrorMessage = "Cost must be greater than zero.")]
        public decimal Cost { get; set; }
        [GreaterThanZeroInt(ErrorMessage = "Qunatity must be greater than zero.")]
        public int Quantity { get; set; }

    }
}
