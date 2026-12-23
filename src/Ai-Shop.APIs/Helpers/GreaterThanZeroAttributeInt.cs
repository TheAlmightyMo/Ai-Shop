using System.ComponentModel.DataAnnotations;

namespace Ai_Shop.APIs.Helpers
{
    public class GreaterThanZeroIntAttribute:ValidationAttribute
    {
       
            protected override ValidationResult IsValid(object value, ValidationContext validationContext)
            {
                if (value is int price && price <= 0)
                {
                    return new ValidationResult($"{validationContext.DisplayName} must be greater than zero.");
                }

                return ValidationResult.Success;
            }
        
    }
}
