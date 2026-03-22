using System.Collections.Generic;
using QuantityMeasurementModelLayer.Entities;

namespace QuantityMeasurementRepoLayer.Interface
{
    public interface IMeasurementRepository
    {
        void Save(MeasurementEntity entity);

        List<MeasurementEntity> GetAll();

        List<MeasurementEntity> GetByOperation(string operation);

        int GetCount();

        void DeleteAll();
    }
}