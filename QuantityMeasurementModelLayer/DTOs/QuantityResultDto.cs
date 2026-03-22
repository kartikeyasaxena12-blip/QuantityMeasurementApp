namespace QuantityMeasurementModelLayer.DTOs
{
    public class QuantityResultDto
    {
        public double Value { get; set; }

        // Unit name (e.g., FEET, KG)
        public string Unit { get; set; } = "";

        public string UnitSymbol { get; set; } = "";
    }
}