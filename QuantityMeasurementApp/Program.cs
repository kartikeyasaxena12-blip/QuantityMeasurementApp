using QuantityMeasurementApp.Interface;
using QuantityMeasurementApp.Menu;

class Program
{
    static void Main()
    {
        IMenuFactory factory = new MenuFactory();
        var menu = factory.CreateMenu();
        menu.Run();
    }
}