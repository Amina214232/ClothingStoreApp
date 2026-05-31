using Microsoft.Data.Sqlite;
using ClotchingStoreApp.Models;
using System.Collections.Generic;

namespace ClotchingStoreApp.Data;

public class ClothingRepository
{
    public List<Clothing> GetAll(string search = "")
    {
        var list = new List<Clothing>();
        using var connection = DbConnectionFactory.Create();
        connection.Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = @"
            SELECT c.Id, c.Name, c.CategoryId, cat.Name AS CategoryName,
                   c.BrandId, b.Name AS BrandName,
                   c.Price, c.Size, c.Quantity, c.Description
            FROM Clothes c
            JOIN Categories cat ON cat.Id = c.CategoryId
            JOIN Brands b ON b.Id = c.BrandId
            WHERE @search = '' 
               OR c.Name LIKE '%' || @search || '%'
               OR cat.Name LIKE '%' || @search || '%'
               OR b.Name LIKE '%' || @search || '%'
            ORDER BY c.Name
        ";
        cmd.Parameters.AddWithValue("@search", search);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new Clothing
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                CategoryId = reader.GetInt32(2),
                CategoryName = reader.GetString(3),
                BrandId = reader.GetInt32(4),
                BrandName = reader.GetString(5),
                Price = reader.GetDecimal(6),
                Size = reader.IsDBNull(7) ? null : reader.GetString(7),
                Quantity = reader.GetInt32(8),
                Description = reader.IsDBNull(9) ? null : reader.GetString(9)
            });
        }
        return list;
    }

    public Clothing? GetById(int id)
    {
        using var connection = DbConnectionFactory.Create();
        connection.Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = @"
            SELECT c.Id, c.Name, c.CategoryId, cat.Name AS CategoryName,
                   c.BrandId, b.Name AS BrandName,
                   c.Price, c.Size, c.Quantity, c.Description
            FROM Clothes c
            JOIN Categories cat ON cat.Id = c.CategoryId
            JOIN Brands b ON b.Id = c.BrandId
            WHERE c.Id = $id
        ";
        cmd.Parameters.AddWithValue("$id", id);
        using var reader = cmd.ExecuteReader();
        if (reader.Read())
        {
            return new Clothing
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                CategoryId = reader.GetInt32(2),
                CategoryName = reader.GetString(3),
                BrandId = reader.GetInt32(4),
                BrandName = reader.GetString(5),
                Price = reader.GetDecimal(6),
                Size = reader.IsDBNull(7) ? null : reader.GetString(7),
                Quantity = reader.GetInt32(8),
                Description = reader.IsDBNull(9) ? null : reader.GetString(9)
            };
        }
        return null;
    }

    public void Add(Clothing clothing)
    {
        using var connection = DbConnectionFactory.Create();
        connection.Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = @"
            INSERT INTO Clothes (Name, CategoryId, BrandId, Price, Size, Quantity, Description)
            VALUES ($name, $catId, $brandId, $price, $size, $qty, $desc)
        ";
        FillParameters(cmd, clothing);
        cmd.ExecuteNonQuery();
    }

    public void Update(Clothing clothing)
    {
        using var connection = DbConnectionFactory.Create();
        connection.Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = @"
            UPDATE Clothes SET 
                Name = $name,
                CategoryId = $catId,
                BrandId = $brandId,
                Price = $price,
                Size = $size,
                Quantity = $qty,
                Description = $desc
            WHERE Id = $id
        ";
        FillParameters(cmd, clothing);
        cmd.Parameters.AddWithValue("$id", clothing.Id);
        cmd.ExecuteNonQuery();
    }

    public void Delete(int id)
    {
        using var connection = DbConnectionFactory.Create();
        connection.Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "DELETE FROM Clothes WHERE Id = $id";
        cmd.Parameters.AddWithValue("$id", id);
        cmd.ExecuteNonQuery();
    }

    private void FillParameters(SqliteCommand cmd, Clothing c)
    {
        cmd.Parameters.AddWithValue("$name", c.Name.Trim());
        cmd.Parameters.AddWithValue("$catId", c.CategoryId);
        cmd.Parameters.AddWithValue("$brandId", c.BrandId);
        cmd.Parameters.AddWithValue("$price", c.Price);
        cmd.Parameters.AddWithValue("$size", c.Size ?? (object)DBNull.Value);
        cmd.Parameters.AddWithValue("$qty", c.Quantity);
        cmd.Parameters.AddWithValue("$desc", c.Description ?? (object)DBNull.Value);
    }
}