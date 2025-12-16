using Microsoft.Data.Sqlite;

namespace DrogariaPDV.Data
{
    public static class Database
    {
        private static string _connectionString =
            @"Data Source=C:\DrogariaPDV\drogaria_pdv.db";

        public static SqliteConnection GetConnection()
        {
            return new SqliteConnection(_connectionString);
        }
    }
}
