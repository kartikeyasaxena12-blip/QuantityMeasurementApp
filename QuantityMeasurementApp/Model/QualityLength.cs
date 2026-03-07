using System;

namespace QuantityMeasurementApp.Model
{
    public class QuantityLength
    {
        private readonly double value;
        private readonly LengthUnit unit;

        public QuantityLength(double value, LengthUnit unit)
        {
            this.value = value;
            this.unit = unit;
        }

        public double Value
        {
            get { return value; }
        }

        public LengthUnit Unit
        {
            get { return unit; }
        }

        private double ConvertToFeet()
        {
            return value * unit.GetConversionFactor();
        }

        public override bool Equals(object? obj)
        {
            if (this == obj)
                return true;

            if (obj == null || obj.GetType() != typeof(QuantityLength))
                return false;

            QuantityLength other = (QuantityLength)obj;

            double thisValue = ConvertToFeet();
            double otherValue = other.ConvertToFeet();

            return Math.Abs(thisValue - otherValue) < 0.0001;
        }

        public override int GetHashCode()
        {
            return ConvertToFeet().GetHashCode();
        }
    }
}