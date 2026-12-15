
using System;
using System.IO;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace CAPS_AI_Web.DataAccessService
{
    public static partial class DataAccess
    {
        private static readonly string _connectionString;

        static DataAccess()
        {
            IConfiguration configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new Exception("Connection string 'DefaultConnection' not found.");
        }

        private static SqlConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }

        public static SqlDataReader ExecuteReader(
            CommandType commandType,
            string commandText,
            SqlParameter[]? parameters)
        {
            SqlConnection connection = CreateConnection();

            try
            {
                SqlCommand command = new SqlCommand(commandText, connection);
                command.CommandType = commandType;

                if (parameters != null)
                    command.Parameters.AddRange(parameters);

                connection.Open();

                return command.ExecuteReader(CommandBehavior.CloseConnection);
            }
            catch
            {
                connection.Dispose();
                throw;
            }
        }

        public static object? ExecuteScalar(
            CommandType commandType,
            string commandText,
            SqlParameter[]? parameters)
        {
            using SqlConnection connection = CreateConnection();
            using SqlCommand command = new SqlCommand(commandText, connection);

            command.CommandType = commandType;

            if (parameters != null)
                command.Parameters.AddRange(parameters);

            connection.Open();

            return command.ExecuteScalar();
        }

        public static int ExecuteNonQuery(
            CommandType commandType,
            string commandText,
            SqlParameter[]? parameters)
        {
            using SqlConnection connection = CreateConnection();
            using SqlCommand command = new SqlCommand(commandText, connection);

            command.CommandType = commandType;

            if (parameters != null)
                command.Parameters.AddRange(parameters);

            connection.Open();

            return command.ExecuteNonQuery();
        }

        public static DataTable ExecuteDataTable(
            CommandType commandType,
            string commandText,
            SqlParameter[]? parameters)
        {
            using SqlConnection connection = CreateConnection();
            using SqlCommand command = new SqlCommand(commandText, connection);

            command.CommandType = commandType;

            if (parameters != null)
                command.Parameters.AddRange(parameters);

            using SqlDataAdapter adapter = new SqlDataAdapter(command);

            DataTable table = new DataTable();
            adapter.Fill(table);

            return table;
        }

        public static DataSet ExecuteDataSet(
            CommandType commandType,
            string commandText,
            SqlParameter[]? parameters)
        {
            using SqlConnection connection = CreateConnection();
            using SqlCommand command = new SqlCommand(commandText, connection);

            command.CommandType = commandType;

            if (parameters != null)
                command.Parameters.AddRange(parameters);

            using SqlDataAdapter adapter = new SqlDataAdapter(command);

            DataSet ds = new DataSet();
            adapter.Fill(ds);

            return ds;
        }

        public static int ExecuteTransaction(
            CommandType commandType,
            string commandText,
            SqlParameter[]? parameters)
        {
            using SqlConnection connection = CreateConnection();

            connection.Open();

            using SqlTransaction transaction = connection.BeginTransaction();

            try
            {
                using SqlCommand command = new SqlCommand(
                    commandText, connection, transaction);

                command.CommandType = commandType;

                if (parameters != null)
                    command.Parameters.AddRange(parameters);

                int rows = command.ExecuteNonQuery();

                transaction.Commit();

                return rows;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public static SqlParameter Parameter(string name, object? value)
        {
            return new SqlParameter(name, value ?? DBNull.Value);
        }

        public static bool IsDBNull(SqlDataReader reader, string columnName)
        {
            return reader.IsDBNull(reader.GetOrdinal(columnName));
        }

        public static object? GetValue(SqlDataReader reader, string columnName)
        {
            if (IsDBNull(reader, columnName))
                return null;

            return reader[columnName];
        }

        public static string GetString(
            SqlDataReader reader,
            string columnName,
            string defaultValue = "")
        {
            int ordinal = reader.GetOrdinal(columnName);

            return reader.IsDBNull(ordinal)
                ? defaultValue
                : reader.GetString(ordinal);
        }

        public static short GetInt16(
            SqlDataReader reader,
            string columnName,
            short defaultValue = 0)
        {
            int ordinal = reader.GetOrdinal(columnName);

            return reader.IsDBNull(ordinal)
                ? defaultValue
                : reader.GetInt16(ordinal);
        }

        public static int GetInt32(
            SqlDataReader reader,
            string columnName,
            int defaultValue = 0)
        {
            int ordinal = reader.GetOrdinal(columnName);

            return reader.IsDBNull(ordinal)
                ? defaultValue
                : Convert.ToInt32(reader.GetValue(ordinal));
        }

        public static long GetInt64(
            SqlDataReader reader,
            string columnName,
            long defaultValue = 0)
        {
            int ordinal = reader.GetOrdinal(columnName);

            return reader.IsDBNull(ordinal)
                ? defaultValue
                : Convert.ToInt64(reader.GetValue(ordinal));
        }

        public static decimal GetDecimal(
            SqlDataReader reader,
            string columnName,
            decimal defaultValue = 0)
        {
            int ordinal = reader.GetOrdinal(columnName);

            return reader.IsDBNull(ordinal)
                ? defaultValue
                : Convert.ToDecimal(reader.GetValue(ordinal));
        }

        public static double GetDouble(
            SqlDataReader reader,
            string columnName,
            double defaultValue = 0)
        {
            int ordinal = reader.GetOrdinal(columnName);

            return reader.IsDBNull(ordinal)
                ? defaultValue
                : Convert.ToDouble(reader.GetValue(ordinal));
        }

        public static float GetFloat(
            SqlDataReader reader,
            string columnName,
            float defaultValue = 0)
        {
            int ordinal = reader.GetOrdinal(columnName);

            return reader.IsDBNull(ordinal)
                ? defaultValue
                : Convert.ToSingle(reader.GetValue(ordinal));
        }

        public static bool GetBoolean(
            SqlDataReader reader,
            string columnName,
            bool defaultValue = false)
        {
            int ordinal = reader.GetOrdinal(columnName);

            return reader.IsDBNull(ordinal)
                ? defaultValue
                : Convert.ToBoolean(reader.GetValue(ordinal));
        }

        public static DateTime GetDateTime(
            SqlDataReader reader,
            string columnName,
            DateTime defaultValue)
        {
            int ordinal = reader.GetOrdinal(columnName);

            return reader.IsDBNull(ordinal)
                ? defaultValue
                : Convert.ToDateTime(reader.GetValue(ordinal));
        }

        public static Guid GetGuid(
            SqlDataReader reader,
            string columnName,
            Guid defaultValue)
        {
            int ordinal = reader.GetOrdinal(columnName);

            return reader.IsDBNull(ordinal)
                ? defaultValue
                : reader.GetGuid(ordinal);
        }

        public static byte[] GetByteArray(
            SqlDataReader reader,
            string columnName)
        {
            int ordinal = reader.GetOrdinal(columnName);

            if (reader.IsDBNull(ordinal))
                return Array.Empty<byte>();

            return (byte[])reader.GetValue(ordinal);
        }

        public static int? GetNullableInt32(
            SqlDataReader reader,
            string columnName)
        {
            int ordinal = reader.GetOrdinal(columnName);

            return reader.IsDBNull(ordinal)
                ? null
                : Convert.ToInt32(reader.GetValue(ordinal));
        }

        public static long? GetNullableInt64(
    SqlDataReader reader,
    string columnName)
        {
            int ordinal = reader.GetOrdinal(columnName);

            return reader.IsDBNull(ordinal)
                ? null
                : Convert.ToInt64(reader.GetValue(ordinal));
        }

        public static DateTime? GetNullableDateTime(
            SqlDataReader reader,
            string columnName)
        {
            int ordinal = reader.GetOrdinal(columnName);

            return reader.IsDBNull(ordinal)
                ? null
                : Convert.ToDateTime(reader.GetValue(ordinal));
        }

        public static decimal? GetNullableDecimal(
            SqlDataReader reader,
            string columnName)
        {
            int ordinal = reader.GetOrdinal(columnName);

            return reader.IsDBNull(ordinal)
                ? null
                : Convert.ToDecimal(reader.GetValue(ordinal));
        }

        public static bool? GetNullableBoolean(
            SqlDataReader reader,
            string columnName)
        {
            int ordinal = reader.GetOrdinal(columnName);

            return reader.IsDBNull(ordinal)
                ? null
                : Convert.ToBoolean(reader.GetValue(ordinal));
        }

        public static bool HasRows(SqlDataReader reader)
        {
            return reader != null && reader.HasRows;
        }
    }
}
