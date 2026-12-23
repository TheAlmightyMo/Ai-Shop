using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ai_Shop.Core.Entities.Order_Aggregate
{
    public class Address
    {
        #region Constructor
        public Address(string firstName, string lName, string street, string city, string country, string? postalCode)
        {
            FirstName = firstName;
            LName = lName;
            Street = street;
            City = city;
            Country = country;
            PostalCode = postalCode;
        }
        public Address()
        {

        }
        #endregion

        #region Properties
        public string FirstName { get; set; }
        public string LName { get; set; }
        public string Street { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public string? PostalCode { get; set; } 
        #endregion

    }
}
