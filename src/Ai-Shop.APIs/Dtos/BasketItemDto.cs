using System.ComponentModel.DataAnnotations;

namespace Ai_Shop.APIs.Dtos
{
    public class BasketItemDto
    {
        [Required]
        public int Id { get; set; }

        [Required]
        public string productName { get; set; }

        [Required]
        public string PictureUrl { get; set; }

        [Required]
        public string size { get; set; }

        [Required]
        public string color { get; set; }

        [Required]
        [Range(0.1, double.MaxValue, ErrorMessage = "Price Must Be Greater than Zero")]
        public decimal Price { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity Must Be One Item at Least")]
        public int Quantity { get; set; }
    }
}
