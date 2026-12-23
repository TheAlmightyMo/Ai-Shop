using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ai_Shop.Core.Entities.Product_Aggregate
{
    public class Review :BaseEntity
    {
        public Review(int rate, int productId, int userId, ICollection<ReviewComment> comments, User user)
        {
            Rate = rate;
            ProductId = productId;
            UserId = userId;
            Comments = comments;
            User = user;
        }
        public Review()
        {
                
        }
         public int Rate { get; set; }  
        
          //ForeignKey => ProdcutId 
         public int ProductId { get; set; }
       
         //Foreign Key => User
         public int UserId { get; set; }
         public virtual ICollection<ReviewComment> Comments { get; set; } = new List<ReviewComment>();   //Navigational Property MANY
         public virtual Product product { get; set; } //Navigational Property =>ONE 
         public virtual User User { get; set; } //Navigational Property => ONE
    }
}
