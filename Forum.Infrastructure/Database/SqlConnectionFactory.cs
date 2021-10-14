using Forum.Application.Configuration.Data;
using System;
using System.Data;
using System.Data.SqlClient;

namespace Forum.Infrastructure.Database
{
    public class SqlConnectionFactory : ISqlConnectionFactory, IDisposable
    {
        private string _connectionString;
        private IDbConnection _connection;

        public SqlConnectionFactory(
            string connectionString
            )
        {
            this._connectionString = connectionString;
        }

        public void Dispose()
        {
            if(this._connection != null || this._connection.State == ConnectionState.Open)
            {
                this._connection.Dispose();
            }
        }

        public IDbConnection GetOpenConnection()
        {
            if(this._connection == null || this._connection.State != ConnectionState.Open)
            {
                this._connection = new SqlConnection(this._connectionString);
                this._connection.Open();
            }

            return this._connection;
        }
    }
}
