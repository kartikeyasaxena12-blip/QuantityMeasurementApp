using QuantityMeasurementBusinessLayer.Service;
using QuantityMeasurementApp.Controllers;
using QuantityMeasurementApp.Interface;

namespace QuantityMeasurementApp.Menu
{
    public class MenuFactory : IMenuFactory
    {
        public IQuantityMeasurementAppMenu CreateMenu()
        {
            var service = new QuantityMeasurementService();
            var controller = new QuantityMeasurementController(service);
            return new QuantityMeasurementAppMenu(controller);
        }
    }
}