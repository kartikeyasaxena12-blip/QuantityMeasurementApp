using QuantityMeasurementApp.Model;

namespace QuantityMeasurementApp.service
{
    public class QuantityMeasurementService
    {
        public bool CheckEquality(QuantityLength q1, QuantityLength q2)
        {
            return q1.Equals(q2);
        }
    }
}