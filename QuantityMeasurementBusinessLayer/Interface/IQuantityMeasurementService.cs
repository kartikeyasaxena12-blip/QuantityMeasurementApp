using System;
using QuantityMeasurementModelLayer.Models;
using QuantityMeasurementModelLayer.DTOs;

namespace QuantityMeasurementBusinessLayer.Interface
{
    public interface IQuantityMeasurementService
    {
        //  Comparison
        ComparisonResultDto Compare<T>(Quantity<T> q1, Quantity<T> q2) where T : struct, Enum;

        //  Conversion
        QuantityResultDto Convert<T>(Quantity<T> quantity, T targetUnit) where T : struct, Enum;

        //  Addition
        QuantityResultDto Add<T>(Quantity<T> q1, Quantity<T> q2) where T : struct, Enum;

        //  Subtraction
        QuantityResultDto Subtract<T>(Quantity<T> q1, Quantity<T> q2) where T : struct, Enum;

        //  Division
        DivisionResultDto Divide<T>(Quantity<T> q1, Quantity<T> q2) where T : struct, Enum;
    }
}