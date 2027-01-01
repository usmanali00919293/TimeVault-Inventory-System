using Microsoft.Data.Sqlite;

namespace TimeVaultInventory
{
    public static class DatabaseHelper
    {
        private static readonly string ConnectionString = "Data Source=timevault.db";

        public static void InitializeDatabase()
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            string createTableQuery = @"
                CREATE TABLE IF NOT EXISTS Watches (
                    ItemID INTEGER PRIMARY KEY AUTOINCREMENT,
                    ModelName TEXT NOT NULL,
                    Brand TEXT NOT NULL,
                    Category TEXT NOT NULL,
                    StrapMaterial TEXT,
                    StockQuantity INTEGER NOT NULL,
                    UnitPrice REAL NOT NULL
                );";

            using var command = new SqliteCommand(createTableQuery, connection);
            command.ExecuteNonQuery();
        }

        public static SqliteConnection GetConnection()
        {
            return new SqliteConnection(ConnectionString);
        }
    }
}