using System;
using System.Data;
using Npgsql;

namespace RoomCondoRentalManagement
{
    public static class DatabaseHelper
    {
        private static readonly string Host = "localhost";
        private static readonly string Port = "5432";
        private static readonly string Database = "room_rental_db";
        private static readonly string Username = "postgres";
        private static readonly string Password = "Sa1234@1234";

        private static readonly string ConnectionString = 
            $"Host={Host};Port={Port};Database={Database};Username={Username};Password={Password};Timeout=15;CommandTimeout=30";

        public static NpgsqlConnection GetConnection()
        {
            return new NpgsqlConnection(ConnectionString);
        }

        // Test database connection
        public static bool TestConnection(out string errorMessage)
        {
            errorMessage = string.Empty;
            try
            {
                using (var conn = GetConnection())
                {
                    conn.Open();
                    return true;
                }
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        // Execute a Query that returns a DataTable (SELECT)
        public static DataTable ExecuteQuery(string query, params NpgsqlParameter[] parameters)
        {
            DataTable dt = new DataTable();
            try
            {
                using (var conn = GetConnection())
                {
                    conn.Open();
                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        if (parameters != null)
                        {
                            cmd.Parameters.AddRange(parameters);
                        }
                        using (var adapter = new NpgsqlDataAdapter(cmd))
                        {
                            adapter.Fill(dt);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Database Query Error: {ex.Message}");
                throw;
            }
            return dt;
        }

        // Execute NonQuery (INSERT, UPDATE, DELETE)
        public static int ExecuteNonQuery(string query, params NpgsqlParameter[] parameters)
        {
            try
            {
                using (var conn = GetConnection())
                {
                    conn.Open();
                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        if (parameters != null)
                        {
                            cmd.Parameters.AddRange(parameters);
                        }
                        return cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Database NonQuery Error: {ex.Message}");
                throw;
            }
        }

        // Execute Scalar (returns single value like COUNT, MAX)
        public static object ExecuteScalar(string query, params NpgsqlParameter[] parameters)
        {
            try
            {
                using (var conn = GetConnection())
                {
                    conn.Open();
                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        if (parameters != null)
                        {
                            cmd.Parameters.AddRange(parameters);
                        }
                        return cmd.ExecuteScalar();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Database Scalar Error: {ex.Message}");
                throw;
            }
        }
    }
}
