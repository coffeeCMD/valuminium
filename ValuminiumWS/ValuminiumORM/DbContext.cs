using System.Data;
using Microsoft.Data.Sqlite;

namespace ValuminiumWS.ValuminiumORM
{
    public class DbContext : IDbContext
    {
        private readonly SqliteConnection _connection;
        private readonly SqliteCommand _command;
        private SqliteTransaction? _transaction;

        // Used by ASP.NET Core Dependency Injection (reads appsettings.json)
        public DbContext(IConfiguration configuration)
        {
            string connectionString = configuration.GetConnectionString("DefaultConnection")
                                      ?? "Data Source=valuminium_y.db";
            _connection = new SqliteConnection(connectionString);
            _command = _connection.CreateCommand();
        }

        // Fallback constructor if instantiated manually with new DbContext()
        public DbContext()
        {
            _connection = new SqliteConnection("Data Source=valuminium_y.db");
            _command = _connection.CreateCommand();
        }

        public void OpenDb()
        {
            if (_connection.State != ConnectionState.Open)
            {
                _connection.Open();

                // Enforce FOREIGN KEY constraints in SQLite
                _command.CommandText = "PRAGMA foreign_keys = ON;";
                _command.ExecuteNonQuery();
            }
        }

        public void CloseDb()
        {
            if (_connection.State != ConnectionState.Closed)
            {
                _connection.Close();
            }
        }

        public IDataReader Select(string sql)
        {
            _command.CommandText = sql;
            return _command.ExecuteReader();
        }

        public int Insert(string sql)
        {
            _command.CommandText = sql;
            return _command.ExecuteNonQuery();
        }

        public int Update(string sql)
        {
            _command.CommandText = sql;
            return _command.ExecuteNonQuery();
        }

        public int Delete(string sql)
        {
            _command.CommandText = sql;
            return _command.ExecuteNonQuery();
        }

        public void BeginTransaction()
        {
            OpenDb();
            _transaction = _connection.BeginTransaction();
            _command.Transaction = _transaction;
        }

        public void Commit()
        {
            _transaction?.Commit();
            _command.Transaction = null;
            _transaction = null;
        }

        public void Rollback()
        {
            _transaction?.Rollback();
            _command.Transaction = null;
            _transaction = null;
        }
    }
}