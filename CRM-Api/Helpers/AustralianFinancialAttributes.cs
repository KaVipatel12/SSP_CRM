using System.ComponentModel.DataAnnotations;

namespace CRM_Api.Helpers
{
    public class AbnAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
            {
                return ValidationResult.Success;
            }

            if (AustralianFinancialValidator.ValidateABN(value.ToString()))
            {
                return ValidationResult.Success;
            }

            return new ValidationResult("Invalid ABN checksum.");
        }
    }

    public class TfnAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
            {
                return ValidationResult.Success;
            }

            if (AustralianFinancialValidator.ValidateTFN(value.ToString()))
            {
                return ValidationResult.Success;
            }

            return new ValidationResult("Invalid TFN checksum.");
        }
    }

    public class AcnAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
            {
                return ValidationResult.Success;
            }

            if (AustralianFinancialValidator.ValidateACN(value.ToString()))
            {
                return ValidationResult.Success;
            }

            return new ValidationResult("Invalid ACN checksum.");
        }
    }
}
