using Microsoft.Data.Sqlite;
using ClotchingStoreApp.Services;

namespace ClotchingStoreApp.Data;

public static class DatabaseInitializer
{
    public static void Initialize()
    {
        using var connection = DbConnectionFactory.Create();
        connection.Open();

        string systemSql = @"
            CREATE TABLE IF NOT EXISTS Roles (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL UNIQUE
            );

            CREATE TABLE IF NOT EXISTS Users (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Login TEXT NOT NULL UNIQUE,
                PasswordHash TEXT NOT NULL,
                PasswordSalt TEXT NOT NULL,
                FullName TEXT NOT NULL,
                RoleId INTEGER NOT NULL,
                IsActive INTEGER NOT NULL DEFAULT 1,
                CreatedAt TEXT NOT NULL,
                FOREIGN KEY (RoleId) REFERENCES Roles(Id)
            );

            CREATE TABLE IF NOT EXISTS LoginAttempts (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                UserLogin TEXT NOT NULL,
                IsSuccess INTEGER NOT NULL,
                Message TEXT NOT NULL,
                CreatedAt TEXT NOT NULL
            );
        ";
        Execute(connection, systemSql);

        string businessSql = @"
            CREATE TABLE IF NOT EXISTS Categories (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL UNIQUE,
                Description TEXT
            );

            CREATE TABLE IF NOT EXISTS Brands (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL UNIQUE,
                Country TEXT
            );

            CREATE TABLE IF NOT EXISTS Clothes (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL,
                CategoryId INTEGER NOT NULL,
                BrandId INTEGER NOT NULL,
                Price DECIMAL(10,2) NOT NULL,
                Size TEXT,
                Quantity INTEGER NOT NULL DEFAULT 0,
                Description TEXT,
                FOREIGN KEY (CategoryId) REFERENCES Categories(Id),
                FOREIGN KEY (BrandId) REFERENCES Brands(Id)
            );
        ";
        Execute(connection, businessSql);

        Execute(connection, @"
            INSERT OR IGNORE INTO Roles (Id, Name) VALUES 
            (1, 'admin'),
            (2, 'operator'),
            (3, 'user');
        ");

        Execute(connection, @"
            INSERT OR IGNORE INTO Categories (Id, Name) VALUES 
            (1, 'Футболки'),
            (2, 'Джинсы');
        ");
        Execute(connection, @"
            INSERT OR IGNORE INTO Brands (Id, Name) VALUES 
            (1, 'Nike'),
            (2, 'Adidas');
        ");
        Execute(connection, @"
            INSERT OR IGNORE INTO Clothes (Id, Name, CategoryId, BrandId, Price, Size, Quantity, Description)
            VALUES 
            (1, 'Футболка Nike Air', 1, 1, 29.99, 'M', 10, 'Хлопок'),
            (2, 'Джинсы Adidas', 2, 2, 59.99, 'L', 5, 'Скинни');
        ");
    }

    private static void Execute(SqliteConnection connection, string sql)
    {
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        command.ExecuteNonQuery();
    }

    public static void CreateDefaultAdmin()
    {
        using var connection = DbConnectionFactory.Create();
        connection.Open();

        using var checkCmd = connection.CreateCommand();
        checkCmd.CommandText = "SELECT COUNT(*) FROM Users WHERE Login = 'admin'";
        long count = (long)checkCmd.ExecuteScalar()!;
        if (count > 0) return;

        string salt = PasswordHasher.GenerateSalt();
        string hash = PasswordHasher.HashPassword("admin123", salt);

        using var cmd = connection.CreateCommand();
        cmd.CommandText = @"
            INSERT INTO Users (Login, PasswordHash, PasswordSalt, FullName, RoleId, IsActive, CreatedAt)
            VALUES ($login, $hash, $salt, $fullName, $roleId, 1, $createdAt)
        ";
        cmd.Parameters.AddWithValue("$login", "admin");
        cmd.Parameters.AddWithValue("$hash", hash);
        cmd.Parameters.AddWithValue("$salt", salt);
        cmd.Parameters.AddWithValue("$fullName", "Administrator");
        cmd.Parameters.AddWithValue("$roleId", 1);
        cmd.Parameters.AddWithValue("$createdAt", DateTime.Now.ToString("s"));
        cmd.ExecuteNonQuery();
    }
}