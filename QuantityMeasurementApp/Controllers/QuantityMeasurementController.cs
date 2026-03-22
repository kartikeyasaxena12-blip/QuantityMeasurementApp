using System;
using QuantityMeasurementBusinessLayer.Interface;
using QuantityMeasurementModelLayer.Models;
using QuantityMeasurementModelLayer.DTOs;

namespace QuantityMeasurementApp.Controllers
{
    public class QuantityMeasurementController
    {
        private readonly IQuantityMeasurementService service;

        //  Constructor Injection
        public QuantityMeasurementController(IQuantityMeasurementService service)
        {
            this.service = service;
        }

        //  Comparison
        public ComparisonResultDto Compare<T>(Quantity<T> q1, Quantity<T> q2) where T : struct, Enum
        {
            return service.Compare(q1, q2);
        }

        //  Conversion
        public QuantityResultDto Convert<T>(Quantity<T> quantity, T targetUnit) where T : struct, Enum
        {
            return service.Convert(quantity, targetUnit);
        }

        //  Addition
        public QuantityResultDto Add<T>(Quantity<T> q1, Quantity<T> q2) where T : struct, Enum
        {
            return service.Add(q1, q2);
        }

        //  Subtraction
        public QuantityResultDto Subtract<T>(Quantity<T> q1, Quantity<T> q2) where T : struct, Enum
        {
            return service.Subtract(q1, q2);
        }

        //  Division
        public DivisionResultDto Divide<T>(Quantity<T> q1, Quantity<T> q2) where T : struct, Enum
        {
            return service.Divide(q1, q2);
        }
    }
}