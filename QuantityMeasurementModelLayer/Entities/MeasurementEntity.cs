using System;

namespace QuantityMeasurementModelLayer.Entities
{
    public class MeasurementEntity
    {
        public string Operation { get; set; }
        public string Result { get; set; }
        public DateTime Timestamp { get; set; }
    }
}