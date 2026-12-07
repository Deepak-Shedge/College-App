using System.ComponentModel.DataAnnotations;
namespace CollegeApp.Validator
{
    public class DateAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var date=(DateTime?)value;

            if(date<DateTime.Now)
            {
                return new ValidationResult("Date is not valid");
            }
            return ValidationResult.Success;
        }
    }
}