using System;

namespace QuantityMeasurementApp.Model
{
    public class Feet
    {
        private readonly double value;

        public Feet(double value)
        {
            this.value = value;
        }

        public double Value
        {
            get { return value; }
        }

        public override bool Equals(object? obj)
        {
            // Same reference
            if (this == obj)
                return true;

            // Null or different type
            if (obj == null || obj.GetType() != this.GetType())
                return false;

            Feet other = (Feet)obj;

            return value.Equals(other.value);
        }

        public override int GetHashCode()
        {
            return value.GetHashCode();
        }
    }
}