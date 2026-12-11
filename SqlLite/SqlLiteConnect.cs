using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Data.Entity;
using System.IO;
using VisionViewers.Data;

namespace VisionViewers.SqlLite
{
    /// <summary>Small helper for parameterized ad-hoc SQLite queries. Prefer VisionDbContext for entities.</summary>
    public static class SqlLiteConnect
    {
        private static readonly string DatabaseFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
        public static readonly string DatabasePath = Path.Combine(DatabaseFolder, "visionviewers-ver2.db");
        private static string ConnectionString { get { return "Data Source=" + DatabasePath + ";Version=3;Foreign Keys=True;"; } }

        public static void Initialize()
        {
            Directory.CreateDirectory(DatabaseFolder);
            VisionDbContext.InitializeDatabase();
            Execute("PRAGMA journal_mode=WAL;");
        }

        private static SQLiteConnection OpenConnection()
        {
            Directory.CreateDirectory(DatabaseFolder);
            SQLiteConnection connection = new SQLiteConnection(ConnectionString);
            try { connection.Open(); return connection; }
            catch { connection.Dispose(); throw; }
        }

        public static int Execute(string sql, params SQLiteParameter[] parameters)
        {
            using (SQLiteConnection connection = OpenConnection())
            using (SQLiteCommand command = new SQLiteCommand(sql, connection))
            {
                if (parameters != null) command.Parameters.AddRange(parameters);
                return command.ExecuteNonQuery();
            }
        }

        public static object Scalar(string sql, params SQLiteParameter[] parameters)
        {
            using (SQLiteConnection connection = OpenConnection())
            using (SQLiteCommand command = new SQLiteCommand(sql, connection))
            {
                if (parameters != null) command.Parameters.AddRange(parameters);
                return command.ExecuteScalar();
            }
        }

        public static DataTable Query(string sql, params SQLiteParameter[] parameters)
        {
            DataTable table = new DataTable();
            using (SQLiteConnection connection = OpenConnection())
            using (SQLiteCommand command = new SQLiteCommand(sql, connection))
            {
                if (parameters != null) command.Parameters.AddRange(parameters);
                using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(command)) adapter.Fill(table);
            }
            return table;
        }
        public static bool AddRows<T>(IEnumerable<T> entities) where T : class, new ()
        {
            using (VisionDbContext context = new VisionDbContext())
            {
                using (var trans = context.Database.BeginTransaction())
                try
                {
                    context.Set<T>().AddRange(entities);
                    context.SaveChanges();
                    trans.Commit();
                    return true;
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    context.LogApps.Add(new Entities.LogApp
                    {
                        LogType = 1, // System error
                        CreateDateTime = DateTime.UtcNow,
                        Value = $"Error adding rows of type {typeof(T).Name}: {ex.Message}"
                    });
                    context.SaveChanges();
                    return false;
                }
            }
        }
        public static bool UpadteRows<T>(IEnumerable<T> entities) where T : class, new()
        {
            using (VisionDbContext context = new VisionDbContext())
            {
                using (var trans = context.Database.BeginTransaction())
                try
                {
                    foreach (T entity in entities)
                    {
                        context.Entry(entity).State = EntityState.Modified;
                    }
                    context.SaveChanges();
                    trans.Commit();
                    return true;
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    context.LogApps.Add(new Entities.LogApp
                    {
                        LogType = 1, // System error
                        CreateDateTime = DateTime.UtcNow,
                        Value = $"Error updating rows of type {typeof(T).Name}: {ex.Message}"
                    });
                    context.SaveChanges();
                    return false;
                }
            }
        }
        public static bool DeleteRows<T>(IEnumerable<T> entities) where T : class, new()
        {
            using (VisionDbContext context = new VisionDbContext())
            {
                using (var trans = context.Database.BeginTransaction())
                try
                {
                    context.Set<T>().RemoveRange(entities);
                    context.SaveChanges();
                    trans.Commit();
                    return true;
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    context.LogApps.Add(new Entities.LogApp
                    {
                        LogType = 1, // System error
                        CreateDateTime = DateTime.UtcNow,
                        Value = $"Error deleting rows of type {typeof(T).Name}: {ex.Message}"
                    });
                    context.SaveChanges();
                    return false;
                }
            }
        }
        public static SQLiteParameter Parameter(string name, object value) { return new SQLiteParameter(name, value ?? DBNull.Value); }
    }
}








