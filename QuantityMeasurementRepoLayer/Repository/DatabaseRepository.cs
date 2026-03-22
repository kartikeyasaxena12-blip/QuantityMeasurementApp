using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using QuantityMeasurementRepoLayer.Interface;
using QuantityMeasurementModelLayer.Entities;
using QuantityMeasurementRepoLayer.Config;

namespace QuantityMeasurementRepoLayer.Repository
{
    public class DatabaseRepository : IMeasurementRepository
    {
        private readonly string _connectionString;

        public DatabaseRepository()
        {
            _connectionString = DatabaseConfig.ConnectionString;
        }

        public void Save(MeasurementEntity entity)
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Open();

            string query = @"INSERT INTO Measurements (Operation, Result, Timestamp)
                             VALUES (@operation, @result, @timestamp)";

            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@operation", entity.Operation);
            command.Parameters.AddWithValue("@result", entity.Result);
            command.Parameters.AddWithValue("@timestamp", entity.Timestamp);

            command.ExecuteNonQuery();
        }

        public List<MeasurementEntity> GetAll()
        {
            var list = new List<MeasurementEntity>();

            using var connection = new SqlConnection(_connectionString);
            connection.Open();

            string query = "SELECT * FROM Measurements";

            using var command = new SqlCommand(query, connection);
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                list.Add(new MeasurementEntity
                {
                    Operation = reader["Operation"].ToString(),
                    Result = reader["Result"].ToString(),
                    Timestamp = Convert.ToDateTime(reader["Timestamp"])
                });
            }

            return list;
        }

        public List<MeasurementEntity> GetByOperation(string operation)
        {
            var list = new List<MeasurementEntity>();

            using var connection = new SqlConnection(_connectionString);
            connection.Open();

            string query = "SELECT * FROM Measurements WHERE Operation = @operation";

            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@operation", operation);

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                list.Add(new MeasurementEntity
                {
                    Operation = reader["Operation"].ToString(),
                    Result = reader["Result"].ToString(),
                    Timestamp = Convert.ToDateTime(reader["Timestamp"])
                });
            }

            return list;
        }

        public int GetCount()
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Open();

            string query = "SELECT COUNT(*) FROM Measurements";

            using var command = new SqlCommand(query, connection);

            return (int)command.ExecuteScalar();
        }

        public void DeleteAll()
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Open();

            string query = "DELETE FROM Measurements";

            using var command = new SqlCommand(query, connection);
            command.ExecuteNonQuery();
        }
    }
}