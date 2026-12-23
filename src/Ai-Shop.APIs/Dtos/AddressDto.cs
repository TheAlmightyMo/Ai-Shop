using System.ComponentModel.DataAnnotations;

namespace Ai_Shop.APIs.Dtos
{
    public class AddressDto
    {
        [Required]
        public string FirstName { get; set; }
        [Required]
        public string LName { get; set; }
        [Required]
        public string Street { get; set; }
        [Required]
        public string City { get; set; }
        [Required]
        public string Country { get; set; }
        public string? PostalCode { get; set; }
    }
}