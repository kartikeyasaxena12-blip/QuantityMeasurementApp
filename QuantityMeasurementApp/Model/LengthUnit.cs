using System;

namespace QuantityMeasurementApp.Model
{
    public enum LengthUnit
    {
        Feet,
        Inch
    }

    public static class LengthUnitExtensions
    {
        public static double GetConversionFactor(this LengthUnit unit)
        {
            switch (unit)
            {
                case LengthUnit.Feet:
                    return 1.0;

                case LengthUnit.Inch:
                    return 1.0 / 12.0;

                default:
                    throw new ArgumentException("Invalid unit");
            }
        }
    }
}