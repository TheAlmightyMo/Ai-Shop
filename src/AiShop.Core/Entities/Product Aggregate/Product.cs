using Ai_Shop.Core.Entities.Product_Aggregate;

using Type = Ai_Shop.Core.Entities.Product_Aggregate.Type;

namespace Ai_Shop.Core.Entities
{
    public class Product:BaseEntity
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public bool IsDesignable { get; set; } //Default value => False 
        public int Quantity { get; set; }
        public DateTimeOffset? DateofCreation { get; set; } = DateTimeOffset.UtcNow;
        //ForeignKey => Type
        public int TypeId { get; set; }
        public  virtual Type Type { get; set; } //Navigational Property => ONE
        public virtual ICollection<Picture> ProdcutPictures { get; set; } = new HashSet<Picture>();  //Navigational Property => MANY
        public virtual ICollection<ProductSize> ProductSizes { get; set; } = new HashSet<ProductSize>();          //Navigational Property => MANY
        public virtual ICollection<ProductColor> ProductColors { get; set; }= new HashSet<ProductColor>();         //Navigational Property => MANY
        public virtual ProductGenderType GenderType { get; set; } //enum 
        public virtual ProductStatus ProductStatus { get; set; } //enum 

        public virtual ICollection<Review> Reviews { get; set; } = new HashSet<Review>(); //Navigational Property => Many
        public virtual ICollection<ProductLogo> ProductLogos { get; set; } = new HashSet<ProductLogo>(); //Navigational Property => Many
        public decimal AverageRate
        {
            get
            {
                if (Reviews.Count == 0)
                {
                    return 0; // Return 0 if there are no reviews
                }

                // Calculate the total sum of ratings
                int totalRating = Reviews.Sum(r => r.Rate);

                // Calculate the average rate
                return (decimal)totalRating / Reviews.Count;
            }
        }
    }
}
