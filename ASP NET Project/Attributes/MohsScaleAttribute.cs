using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace ASP_NET_Project.Attributes
{
    public class MohsScaleAttribute : ValidationAttribute
    {
        public MohsScaleAttribute()
            : base("The Mohs scale value must be between 1 and 10.")
        {  
        }

        public override bool IsValid(object? value)
        {
            if(value is not string text || string.IsNullOrWhiteSpace(text))
            {
                return false;
            }

            var parts = text.Split('-', StringSplitOptions.TrimEntries);
            if(parts.Length > 2)
            {
                return false;
            }

            var numbers = new List<double>();
            foreach (var part in parts)
            {
                if (!double.TryParse(part, NumberStyles.AllowDecimalPoint,
                        CultureInfo.InvariantCulture, out double number)
                    || number < 1 || number > 10)
                {
                    return false;
                }

                numbers.Add(number);
            }

            return numbers.Count == 1 || numbers[0] <= numbers[1];
        }
    }
}
