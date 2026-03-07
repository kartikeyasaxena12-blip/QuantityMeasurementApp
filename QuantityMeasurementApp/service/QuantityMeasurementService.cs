using QuantityMeasurementApp.Model;

namespace QuantityMeasurementApp.service
{
    public class QuantityMeasurementService
    {
        public bool CheckFeetEquality(Feet f1, Feet f2)
        {
            return f1.Equals(f2);
        }

        public bool CheckInchesEquality(Inches i1, Inches i2)
        {
            return i1.Equals(i2);
        }
    }
}