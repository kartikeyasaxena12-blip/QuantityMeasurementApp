using System;
using QuantityMeasurementBusinessLayer.Interface;
using QuantityMeasurementModelLayer.Models;
using QuantityMeasurementModelLayer.DTOs;
using QuantityMeasurementModelLayer.Entities;
using QuantityMeasurementRepoLayer.Interface;

namespace QuantityMeasurementBusinessLayer.Service
{
    public class QuantityMeasurementService : IQuantityMeasurementService
    {
        private readonly IMeasurementRepository _repository;

        public QuantityMeasurementService(IMeasurementRepository repository)
        {
            _repository = repository;
        }

        public ComparisonResultDto Compare<T>(Quantity<T> q1, Quantity<T> q2) where T : struct, Enum
        {
            var result = q1.Equals(q2);

            Save("COMPARE", q1.ToString());

            return new ComparisonResultDto { AreEqual = result };
        }

        public QuantityResultDto Convert<T>(Quantity<T> quantity, T targetUnit) where T : struct, Enum
        {
            var result = quantity.ConvertTo(targetUnit);

            Save("CONVERT", result.ToString());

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

            Save("ADD", result.ToString());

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

            Save("SUBTRACT", result.ToString());

            return new QuantityResultDto
            {
                Value = result.Value,
                Unit = result.Unit.ToString(),
                UnitSymbol = result.ToString().Split(' ')[1]
            };
        }

        public DivisionResultDto Divide<T>(Quantity<T> q1, Quantity<T> q2) where T : struct, Enum
        {
            var ratio = q1.Divide(q2);

            Save("DIVIDE", ratio.ToString());

            return new DivisionResultDto { Ratio = ratio };
        }

        private void Save(string operation, string result)
        {
            _repository.Save(new MeasurementEntity
            {
                Operation = operation,
                Result = result,
                Timestamp = DateTime.Now
            });
        }
    }
}