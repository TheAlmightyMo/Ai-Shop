using Ai_Shop.Core.Entities.Product_Aggregate;


namespace Ai_Shop.APIs.Dtos
{
    public class ProductToReturnDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public int TypeId { get; set; }
        public string? Type { get; set; }
        public string? GenderType { get; set; }
        public string? ProductStatus { get; set; }
        public int Quantity { get; set; }
       
        public ICollection<string> ProductPictures { get; set; } = new List<string>();
        public ICollection<ProductSizeDto> ProductSize { get; set; } = new List<ProductSizeDto>();
        //public ICollection<int> ProductSizeIds { get; set; } = new List<int>();
        public ICollection<ProductColorDto> ProductColor{ get; set; } = new List<ProductColorDto>();
        //public ICollection<int> ProductColorIds { get; set; } = new List<int>();
        //public List<int> Rate { get; set; } =new List<int>();
        public ICollection<ReviewToReturnDto> Reviews { get; set; } = new List<ReviewToReturnDto>();
        public decimal AverageRate { get; set; }
        

    }
    //public class ProductPictureDto
    //{
    //    public string PictureURL { get; set; }
    //    public int ProductId { get; set; }
    //    public int Id { get; set; }
    //}

    public class ProductSizeDto
    {
        public string sizename { get; set; }
        public int SizeId { get; set; }
    }

    public class ProductColorDto
    {
        public string colorname { get; set; }
        public int ColorId { get; set; }
    }

}
