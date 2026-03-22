using QuantityMeasurementBusinessLayer.Service;
using QuantityMeasurementApp.Controllers;
using QuantityMeasurementApp.Interface;
using QuantityMeasurementRepoLayer.Interface;
using QuantityMeasurementRepoLayer.Repository;

namespace QuantityMeasurementApp.Menu
{
    public class MenuFactory : IMenuFactory
    {
        public IQuantityMeasurementAppMenu CreateMenu()
        {
            IMeasurementRepository repository = new DatabaseRepository();

            var service = new QuantityMeasurementService(repository);

            var controller = new QuantityMeasurementController(service);

            return new QuantityMeasurementAppMenu(controller);
        }
    }
}