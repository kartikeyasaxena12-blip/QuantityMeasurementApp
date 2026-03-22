using System.Collections.Generic;
using System.Linq;
using QuantityMeasurementRepoLayer.Interface;
using QuantityMeasurementModelLayer.Entities;

namespace QuantityMeasurementRepoLayer.Repository
{
    public class InMemoryCacheRepository : IMeasurementRepository
    {
        private static readonly List<MeasurementEntity> _data = new();

        public void Save(MeasurementEntity entity)
        {
            _data.Add(entity);
        }

        public List<MeasurementEntity> GetAll()
        {
            return new List<MeasurementEntity>(_data);
        }

        public List<MeasurementEntity> GetByOperation(string operation)
        {
            return _data.Where(x => x.Operation == operation).ToList();
        }

        public int GetCount()
        {
            return _data.Count;
        }

        public void DeleteAll()
        {
            _data.Clear();
        }
    }
}