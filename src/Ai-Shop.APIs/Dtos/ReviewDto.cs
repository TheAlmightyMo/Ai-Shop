using Ai_Shop.Core.Entities;
using Ai_Shop.Core.Entities.Product_Aggregate;
using System.ComponentModel.DataAnnotations;

namespace Ai_Shop.APIs.Dtos
{
    public class ReviewDto
    {
        [Required]
        [Range(1,5)]
        public int Rate { get; set; }
        [Required]
        public int ProductId { get; set; }
        
        public string? Comments { get; set; } 
     
    }
}
