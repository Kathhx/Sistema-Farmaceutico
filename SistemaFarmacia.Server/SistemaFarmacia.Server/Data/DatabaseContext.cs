using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace SistemaFarmacia.Server.Data
{
    public class DatabaseContext : IDisposable
    {
        private readonly string _connectionString;
        private SqlConnection _connection;

        public DatabaseContext()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["FarmaciaDB"].ConnectionString;
        }

        public SqlConnection GetConnection()
        {
            if (_connection == null)
            {
                _connection = new SqlConnection(_connectionString);
            }

            if (_connection.State != ConnectionState.Open)
            {
                _connection.Open();
            }

            return _connection;
        }

        public SqlCommand CreateCommand(string procedureName)
        {
            var command = new SqlCommand(procedureName, GetConnection())
            {
                CommandType = CommandType.StoredProcedure
            };
            return command;
        }

        public void Dispose()
        {
            _connection?.Close();
            _connection?.Dispose();
        }
    }
}
