using System;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace FinalLabWeb.Attributes
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
    public class PhoneCheckAttribute : ValidationAttribute
    {
        public string RE { get; }

        public PhoneCheckAttribute(string re)
        {
            RE = re;
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value == null) return ValidationResult.Success;

            if (Regex.IsMatch(value.ToString()!, RE)) return ValidationResult.Success;

            return new ValidationResult($"{validationContext.DisplayName} must match phone number format.");
        }
    }
}
