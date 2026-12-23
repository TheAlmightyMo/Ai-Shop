using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ai_Shop.Core.Entities.Product_Aggregate
{
    public class ReviewComment :BaseEntity
    {
        public string CommentText { get; set; }

        //ForeignKey => ProductReviewId 
        public int? ProductReviewId { get; set; }
        public virtual Review ProductReview { get; set; } //Navigational Property One 
    }
} 
