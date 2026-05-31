using Microsoft.Data.Sqlite;

namespace ClotchingStoreApp.Data;

public static class DbConnectionFactory
{
    private const string ConnectionString = "Data Source=clothingstore.db";

    public static SqliteConnection Create()
    {
        return new SqliteConnection(ConnectionString);
    }
}