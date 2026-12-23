using Ai_Shop.APIs.Helpers;
using Ai_Shop.Core.Entities.Product_Aggregate;
using System.ComponentModel.DataAnnotations;
using Type = Ai_Shop.Core.Entities.Product_Aggregate.Type;

namespace Ai_Shop.APIs.Dtos
{
    public class ProductDto
    {
        [Required]
        public string Name { get; set; }
        [Required]

        public string Description { get; set; }

        [GreaterThanZeroDecimal(ErrorMessage = "Price must be greater than zero.")]
        
        public decimal Price { get; set; }
        public bool IsDesignable { get; set; }
        [GreaterThanZeroInt(ErrorMessage = "Qunatity must be greater than zero.")]
        public int Quantity { get; set; }
        
        //ForeignKey => Type
        public int TypeId { get; set; }
        public  ICollection<IFormFile> ProdcutPictures { get; set; } = new List<IFormFile>(); 
        public  ICollection<int> ProductSizes { get; set; } = new List<int>();
        public  ICollection<int> ProductColors { get; set; } = new List<int>();
        public  ProductGenderType GenderType { get; set; } //enum 
        public  ProductStatus ProductStatus { get; set; } //enum 

        
       
    }
}
