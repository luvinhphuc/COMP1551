namespace Festify.Models
{
    //constructors and property setters share these checks
    //so loading and editing follow the same storage limits
    internal static class ModelValidation
    {
        internal static string Text(string value, int maxLength, string parameterName)
        {
            if (value == null)
                throw new ArgumentNullException(parameterName);
            //empty text fits the storage rules, but null
            //and overlong values do not
            if (value.Length > maxLength)
            {
                throw new ArgumentException($"{parameterName} must contain at most {maxLength} characters.");
            }

            //return the original text so validation
            //does not silently change contact details
            return value;
        }

        //zero is reserved for records awaiting their first save
        internal static int Identity(int value, string parameterName)
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(parameterName, value, "Value cannot be negative.");
            return value;
        }

        //reject amounts that would overflow
        //or lose precision in storage
        internal static decimal Money(decimal value, string parameterName)
        {
            //money columns have twelve digits in total,
            //including two after the decimal point
            //the equality check allows trailing zeroes
            //without rounding away a meaningful digit
            if (value < 0 || value > 9_999_999_999.99m || decimal.Round(value, 2) != value)
            {
                throw new ArgumentException(
                    $"{parameterName} must be between 0 and 9999999999.99 with at most two decimal places (DECIMAL(12,2)).");
            }

            return value;
        }
    }
}
