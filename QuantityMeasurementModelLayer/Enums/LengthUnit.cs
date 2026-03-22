namespace QuantityMeasurementModelLayer.Enums
{
    public enum LengthUnit 
    {
        Inches,
        Feet,
        Yards,
        Centimeters
    }

    public static class LengthUnitExtensions
    {
        private static readonly double[] ToInchesFactor =
        {
            1.0,      // Inches
            12.0,     // Feet
            36.0,     // Yards
            0.393701  // Centimeters
        };

        public static double GetConversionFactor(this LengthUnit unit)
        {
            return ToInchesFactor[(int)unit];
        }

        public static double ConvertToBase(this LengthUnit unit, double value)
        {
            return value * unit.GetConversionFactor();
        }

        public static double ConvertFromBase(this LengthUnit unit, double baseValue)
        {
            return baseValue / unit.GetConversionFactor();
        }

        public static string GetSymbol(this LengthUnit unit)
        {
            return unit switch
            {
                LengthUnit.Inches => "in",
                LengthUnit.Feet => "ft",
                LengthUnit.Yards => "yd",
                LengthUnit.Centimeters => "cm",
                _ => unit.ToString().ToLower()
            };
        }
    }
}