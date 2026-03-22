using System;
using QuantityMeasurementBusinessLayer.Interface;
using QuantityMeasurementModelLayer.Models;
using QuantityMeasurementModelLayer.DTOs;

namespace QuantityMeasurementBusinessLayer.Service
{
    public class QuantityMeasurementService : IQuantityMeasurementService
    {
        public ComparisonResultDto Compare<T>(Quantity<T> q1, Quantity<T> q2) where T : struct, Enum
        {
            return new ComparisonResultDto
            {
                AreEqual = q1.Equals(q2)
            };
        }

        public QuantityResultDto Convert<T>(Quantity<T> quantity, T targetUnit) where T : struct, Enum
        {
            var result = quantity.ConvertTo(targetUnit);

            return new QuantityResultDto
            {
                Value = result.Value,
                Unit = result.Unit.ToString(),
                UnitSymbol = result.ToString().Split(' ')[1]
            };
        }

        public QuantityResultDto Add<T>(Quantity<T> q1, Quantity<T> q2) where T : struct, Enum
        {
            var result = q1.Add(q2);

            return new QuantityResultDto
            {
                Value = result.Value,
                Unit = result.Unit.ToString(),
                UnitSymbol = result.ToString().Split(' ')[1]
            };
        }

        public QuantityResultDto Subtract<T>(Quantity<T> q1, Quantity<T> q2) where T : struct, Enum
        {
            var result = q1.Subtract(q2);

            return new QuantityResultDto
            {
                Value = result.Value,
                Unit = result.Unit.ToString(),
                UnitSymbol = result.ToString().Split(' ')[1]
            };
        }

        public DivisionResultDto Divide<T>(Quantity<T> q1, Quantity<T> q2) where T : struct, Enum
        {
            return new DivisionResultDto
            {
                Ratio = q1.Divide(q2)
            };
        }
    }
}