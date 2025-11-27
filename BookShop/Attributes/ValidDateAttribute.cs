using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace BookShop.Attributes
{
    public class ValidDateAttribute: ValidationAttribute
    {
        public string DayProperty { get; }
        public string MonthProperty { get; }
        public string YearProperty { get; }

        public ValidDateAttribute(string dayProperty, string monthProperty, string yearProperty)
        {
            DayProperty = dayProperty;
            MonthProperty = monthProperty;
            YearProperty = yearProperty;
            ErrorMessage = "Ngày không hợp lệ.";
        }
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var dayProp = validationContext.ObjectType.GetProperty(DayProperty);
            var monthProp = validationContext.ObjectType.GetProperty(MonthProperty);
            var yearProp = validationContext.ObjectType.GetProperty(YearProperty);

            if (dayProp == null || monthProp == null || yearProp == null)
                return new ValidationResult("Ngày, tháng, năm không được để trống.");

            int day = (int)dayProp.GetValue(validationContext.ObjectInstance);
            int month = (int)monthProp.GetValue(validationContext.ObjectInstance);
            int year = (int)yearProp.GetValue(validationContext.ObjectInstance);

            try
            {
                var date = new DateTime(year, month, day);
            }
            catch
            {
                return new ValidationResult(ErrorMessage);
            }

            return ValidationResult.Success;
        }
    }
}