using Microsoft.Data.Sqlite;
using ClotchingStoreApp.Models;
using System.Collections.Generic;

namespace ClotchingStoreApp.Data;

public class CategoryRepository
{
    public List<Category> GetAll(string search = "")
    {
        var list = new List<Category>();
        using var connection = DbConnectionFactory.Create();
        connection.Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = @"
            SELECT Id, Name, Description FROM Categories
            WHERE @search = '' OR Name LIKE '%' || @search || '%'
            ORDER BY Name
        ";
        cmd.Parameters.AddWithValue("@search", search);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new Category
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Description = reader.IsDBNull(2) ? null : reader.GetString(2)
            });
        }
        return list;
    }

    public Category? GetById(int id)
    {
        using var connection = DbConnectionFactory.Create();
        connection.Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT Id, Name, Description FROM Categories WHERE Id = $id";
        cmd.Parameters.AddWithValue("$id", id);
        using var reader = cmd.ExecuteReader();
        if (reader.Read())
        {
            return new Category
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Description = reader.IsDBNull(2) ? null : reader.GetString(2)
            };
        }
        return null;
    }

    public void Add(Category category)
    {
        using var connection = DbConnectionFactory.Create();
        connection.Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = @"
            INSERT INTO Categories (Name, Description)
            VALUES ($name, $desc)
        ";
        cmd.Parameters.AddWithValue("$name", category.Name.Trim());
        cmd.Parameters.AddWithValue("$desc", category.Description ?? (object)DBNull.Value);
        cmd.ExecuteNonQuery();
    }

    public void Update(Category category)
    {
        using var connection = DbConnectionFactory.Create();
        connection.Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = @"
            UPDATE Categories SET Name = $name, Description = $desc
            WHERE Id = $id
        ";
        cmd.Parameters.AddWithValue("$name", category.Name.Trim());
        cmd.Parameters.AddWithValue("$desc", category.Description ?? (object)DBNull.Value);
        cmd.Parameters.AddWithValue("$id", category.Id);
        cmd.ExecuteNonQuery();
    }

    public void Delete(int id)
    {
        using var connection = DbConnectionFactory.Create();
        connection.Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "DELETE FROM Categories WHERE Id = $id";
        cmd.Parameters.AddWithValue("$id", id);
        cmd.ExecuteNonQuery();
    }
}