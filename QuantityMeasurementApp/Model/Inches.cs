using System;

namespace QuantityMeasurementApp.Model
{
    public class Inches
    {
        private readonly double value;

        public Inches(double value)
        {
            this.value = value;
        }

        public double Value
        {
            get { return value; }
        }

        public override bool Equals(object? obj)
        {
            if (this == obj)
                return true;

            if (obj == null || obj.GetType() != this.GetType())
                return false;

            Inches other = (Inches)obj;

            return value.Equals(other.value);
        }

        public override int GetHashCode()
        {
            return value.GetHashCode();
        }
    }
}