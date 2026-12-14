using System;

namespace UBFBaseLibrary.Models
{
    public static class UBF_Extensions
    {
        public static double? RoundSmart(object input)
        {
            if (input is null) return null;

            if (double.TryParse(input?.ToString(), out double value))
            {
                double absValue = Math.Abs(value);

                if (absValue <= 0.000001) value = Math.Round(value, 8);
                else if (absValue <= 0.00001) value = Math.Round(value, 7);
                else if (absValue <= 0.0001) value = Math.Round(value, 6);
                else if (absValue <= 0.001) value = Math.Round(value, 5);
                else if (absValue <= 0.01) value = Math.Round(value, 4);
                else if (absValue <= 0.1) value = Math.Round(value, 3);
                else if (absValue <= 100) value = Math.Round(value, 2);
                else if (absValue <= 500) value = Math.Round(value, 1);
                else value = Math.Round(value);

                return value;
            }

            return null;
        }

        public static double? Round(object input, int digits)
        {
            if (input != null && double.TryParse(input.ToString(), out double value))
            {
                return Math.Round(value, digits);
            }

            return null;
        }

        public static double? NullIfNil(double? value)
        {
            if(!value.HasValue || value == 0) return null;

            return value;
        }
    }
}
