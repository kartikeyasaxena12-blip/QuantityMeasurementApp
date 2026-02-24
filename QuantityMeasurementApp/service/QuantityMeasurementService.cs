using QuantityMeasurementApp.Model;

namespace QuantityMeasurementApp.service
{
    public class QuantityMeasurementService
    {
        public bool CheckEquality(Feet f1, Feet f2)
        {
            return f1.Equals(f2);
        }
    }
}