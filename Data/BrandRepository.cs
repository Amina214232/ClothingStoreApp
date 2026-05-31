using Microsoft.Data.Sqlite;
using ClotchingStoreApp.Models;
using System.Collections.Generic;

namespace ClotchingStoreApp.Data;

public class BrandRepository
{
    public List<Brand> GetAll(string search = "")
    {
        var list = new List<Brand>();
        using var connection = DbConnectionFactory.Create();
        connection.Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = @"
            SELECT Id, Name, Country FROM Brands
            WHERE @search = '' OR Name LIKE '%' || @search || '%'
            ORDER BY Name
        ";
        cmd.Parameters.AddWithValue("@search", search);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new Brand
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Country = reader.IsDBNull(2) ? null : reader.GetString(2)
            });
        }
        return list;
    }

    public Brand? GetById(int id)
    {
        using var connection = DbConnectionFactory.Create();
        connection.Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT Id, Name, Country FROM Brands WHERE Id = $id";
        cmd.Parameters.AddWithValue("$id", id);
        using var reader = cmd.ExecuteReader();
        if (reader.Read())
        {
            return new Brand
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Country = reader.IsDBNull(2) ? null : reader.GetString(2)
            };
        }
        return null;
    }

    public void Add(Brand brand)
    {
        using var connection = DbConnectionFactory.Create();
        connection.Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "INSERT INTO Brands (Name, Country) VALUES ($name, $country)";
        cmd.Parameters.AddWithValue("$name", brand.Name.Trim());
        cmd.Parameters.AddWithValue("$country", brand.Country ?? (object)DBNull.Value);
        cmd.ExecuteNonQuery();
    }

    public void Update(Brand brand)
    {
        using var connection = DbConnectionFactory.Create();
        connection.Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "UPDATE Brands SET Name = $name, Country = $country WHERE Id = $id";
        cmd.Parameters.AddWithValue("$name", brand.Name.Trim());
        cmd.Parameters.AddWithValue("$country", brand.Country ?? (object)DBNull.Value);
        cmd.Parameters.AddWithValue("$id", brand.Id);
        cmd.ExecuteNonQuery();
    }

    public void Delete(int id)
    {
        using var connection = DbConnectionFactory.Create();
        connection.Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "DELETE FROM Brands WHERE Id = $id";
        cmd.Parameters.AddWithValue("$id", id);
        cmd.ExecuteNonQuery();
    }
}