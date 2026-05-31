using Microsoft.Data.Sqlite;
using ClotchingStoreApp.Models;
using System.Collections.Generic;

namespace ClotchingStoreApp.Data;

public class RoleRepository
{
    public List<Role> GetAll()
    {
        var roles = new List<Role>();
        using var connection = DbConnectionFactory.Create();
        connection.Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT Id, Name FROM Roles ORDER BY Id";
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            roles.Add(new Role { Id = reader.GetInt32(0), Name = reader.GetString(1) });
        }
        return roles;
    }
}