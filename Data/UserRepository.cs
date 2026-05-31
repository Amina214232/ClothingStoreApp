using Microsoft.Data.Sqlite;
using ClotchingStoreApp.Models;
using ClotchingStoreApp.Services;
using System.Collections.Generic;

namespace ClotchingStoreApp.Data;

public class UserRepository
{
    public User? FindByLogin(string login)
    {
        using var connection = DbConnectionFactory.Create();
        connection.Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = @"
            SELECT u.Id, u.Login, u.PasswordHash, u.PasswordSalt, u.FullName, u.IsActive, u.CreatedAt, r.Name AS RoleName
            FROM Users u
            JOIN Roles r ON r.Id = u.RoleId
            WHERE u.Login = $login
        ";
        cmd.Parameters.AddWithValue("$login", login);
        using var reader = cmd.ExecuteReader();
        if (!reader.Read()) return null;

        return new User
        {
            Id = reader.GetInt32(0),
            Login = reader.GetString(1),
            PasswordHash = reader.GetString(2),
            PasswordSalt = reader.GetString(3),
            FullName = reader.GetString(4),
            IsActive = reader.GetInt32(5) == 1,
            CreatedAt = DateTime.Parse(reader.GetString(6)),
            RoleName = reader.GetString(7)
        };
    }

    public bool LoginExists(string login)
    {
        return FindByLogin(login) != null;
    }

    public void CreateUser(string login, string password, string fullName, int roleId)
    {
        string salt = PasswordHasher.GenerateSalt();
        string hash = PasswordHasher.HashPassword(password, salt);

        using var connection = DbConnectionFactory.Create();
        connection.Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = @"
            INSERT INTO Users (Login, PasswordHash, PasswordSalt, FullName, RoleId, IsActive, CreatedAt)
            VALUES ($login, $hash, $salt, $fullName, $roleId, 1, $createdAt)
        ";
        cmd.Parameters.AddWithValue("$login", login);
        cmd.Parameters.AddWithValue("$hash", hash);
        cmd.Parameters.AddWithValue("$salt", salt);
        cmd.Parameters.AddWithValue("$fullName", fullName);
        cmd.Parameters.AddWithValue("$roleId", roleId);
        cmd.Parameters.AddWithValue("$createdAt", DateTime.Now.ToString("s"));
        cmd.ExecuteNonQuery();
    }

    public void AddLoginAttempt(string login, bool success, string message)
    {
        using var connection = DbConnectionFactory.Create();
        connection.Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = @"
            INSERT INTO LoginAttempts (UserLogin, IsSuccess, Message, CreatedAt)
            VALUES ($login, $success, $message, $createdAt)
        ";
        cmd.Parameters.AddWithValue("$login", login);
        cmd.Parameters.AddWithValue("$success", success ? 1 : 0);
        cmd.Parameters.AddWithValue("$message", message);
        cmd.Parameters.AddWithValue("$createdAt", DateTime.Now.ToString("s"));
        cmd.ExecuteNonQuery();
    }

    public List<User> GetAllUsers()
    {
        var users = new List<User>();
        using var connection = DbConnectionFactory.Create();
        connection.Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = @"
            SELECT u.Id, u.Login, u.FullName, u.IsActive, r.Name AS RoleName
            FROM Users u
            JOIN Roles r ON r.Id = u.RoleId
            ORDER BY u.Id
        ";
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            users.Add(new User
            {
                Id = reader.GetInt32(0),
                Login = reader.GetString(1),
                FullName = reader.GetString(2),
                IsActive = reader.GetInt32(3) == 1,
                RoleName = reader.GetString(4)
            });
        }
        return users;
    }

    public void UpdateUserRole(int userId, int roleId)
    {
        using var connection = DbConnectionFactory.Create();
        connection.Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "UPDATE Users SET RoleId = $roleId WHERE Id = $id";
        cmd.Parameters.AddWithValue("$roleId", roleId);
        cmd.Parameters.AddWithValue("$id", userId);
        cmd.ExecuteNonQuery();
    }

    public void SetUserActive(int userId, bool isActive)
    {
        using var connection = DbConnectionFactory.Create();
        connection.Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "UPDATE Users SET IsActive = $active WHERE Id = $id";
        cmd.Parameters.AddWithValue("$active", isActive ? 1 : 0);
        cmd.Parameters.AddWithValue("$id", userId);
        cmd.ExecuteNonQuery();
    }
}