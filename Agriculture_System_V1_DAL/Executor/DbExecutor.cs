using System;
using System.Collections.Generic;
using System.Text;

namespace Agriculture_System_V1_DAL.Executor
{
    using System.Data;
    using Microsoft.Data.SqlClient;

    public class DbExecutor : IDisposable
    {
        private readonly string _connectionString;
        private SqlConnection _connection;
        private SqlTransaction _transaction;

        public DbExecutor(string connectionString)
        {
            _connectionString = connectionString;
        }

        // =========================
        // OPEN CONNECTION (LAZY)
        // =========================
        private SqlConnection GetConnection()
        {
            if (_connection == null)
            {
                _connection = new SqlConnection(_connectionString);
                _connection.Open();
            }

            return _connection;
        }

        // =========================
        // BEGIN TRANSACTION
        // =========================
        public void BeginTransaction()
        {
            var conn = GetConnection();

            if (_transaction != null)
                throw new Exception("Transaction already started");

            _transaction = conn.BeginTransaction();
        }

        // =========================
        // COMMIT
        // =========================
        public void Commit()
        {
            _transaction?.Commit();
            _transaction = null;
        }

        // =========================
        // ROLLBACK
        // =========================
        public void Rollback()
        {
            _transaction?.Rollback();
            _transaction = null;
        }

        // =========================
        // NON QUERY
        // =========================
        public int ExecuteNonQuery(string spName, params SqlParameter[] parameters)
        {
            using (SqlCommand cmd = new SqlCommand(spName, GetConnection()))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddRange(parameters);

                if (_transaction != null)
                    cmd.Transaction = _transaction;

                return cmd.ExecuteNonQuery();
            }
        }

        // =========================
        // SCALAR
        // =========================
        public object ExecuteScalar(string spName, params SqlParameter[] parameters)
        {
            using (SqlCommand cmd = new SqlCommand(spName, GetConnection()))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddRange(parameters);

                if (_transaction != null)
                    cmd.Transaction = _transaction;

                return cmd.ExecuteScalar();
            }
        }

        // =========================
        // READER
        // =========================
        public SqlDataReader ExecuteReader(string spName, params SqlParameter[] parameters)
        {
            SqlCommand cmd = new SqlCommand(spName, GetConnection());

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddRange(parameters);

            if (_transaction != null)
                cmd.Transaction = _transaction;

            return cmd.ExecuteReader();
        }

        // =========================
        // DISPOSE
        // =========================
        public void Dispose()
        {
            if (_transaction != null)
            {
                _transaction.Dispose();
                _transaction = null;
            }

            if (_connection != null)
            {
                if (_connection.State != ConnectionState.Closed)
                    _connection.Close();

                _connection.Dispose();
                _connection = null;
            }
        }
    }


}
