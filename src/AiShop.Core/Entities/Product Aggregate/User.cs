using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ai_Shop.Core.Entities.Product_Aggregate
{
    public class User :BaseEntity
    {
        public User(string name, string email)
        {
            Name = name;
            Email = email;
        }
        public User()
        {
            
        }
        public string Name { get; set; }
        public string Email { get; set; }

        public virtual ICollection<Review> Reviews { get; set; } = new HashSet<Review>(); //Navigational Property => many
    }
}
