using System.ComponentModel.DataAnnotations;

namespace Ai_Shop.APIs.Helpers
{
    public class GreaterThanZeroDecimalAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value is decimal price && price <= 0)
            {
                return new ValidationResult($"{validationContext.DisplayName} must be greater than zero.");
            }

            return ValidationResult.Success;
        }
    } 
}
