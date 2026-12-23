using Ai_Shop.Core.Entities.Product_Aggregate;

namespace Ai_Shop.APIs.Dtos
{
    public class OrderItemDto
    {
        public int Id { get; set; }
        public virtual ICollection<PictureDto> PictureUrl { get; set; } = new List<PictureDto>();
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string ProductSize { get; set; }
        public string ProductColor { get; set; }

    }
}