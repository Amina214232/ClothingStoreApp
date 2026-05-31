using Microsoft.Data.Sqlite;
using ClotchingStoreApp.Models;
using System.Collections.Generic;

namespace ClotchingStoreApp.Data;

public class LoginAttemptRepository
{
    public List<LoginAttempt> GetAll()
    {
        var list = new List<LoginAttempt>();
        using var connection = DbConnectionFactory.Create();
        connection.Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT Id, UserLogin, IsSuccess, Message, CreatedAt FROM LoginAttempts ORDER BY CreatedAt DESC";
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new LoginAttempt
            {
                Id = reader.GetInt32(0),
                UserLogin = reader.GetString(1),
                IsSuccess = reader.GetInt32(2) == 1,
                Message = reader.GetString(3),
                CreatedAt = DateTime.Parse(reader.GetString(4))
            });
        }
        return list;
    }
}