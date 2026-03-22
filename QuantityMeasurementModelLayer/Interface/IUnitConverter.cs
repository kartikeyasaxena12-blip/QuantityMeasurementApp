namespace QuantityMeasurementModelLayer.Interface
{
    public interface IUnitConverter<T> where T : struct, Enum
    {
        double ConvertToBase(double value, T unit);

        double ConvertFromBase(double baseValue, T unit);

        string GetSymbol(T unit);
    }
}