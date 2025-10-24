using Microsoft.Data.SqlClient;
using NickInventoryAuditor.DataAccess.Models;

namespace NickInventoryAuditor.DataAccess.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly string _connectionString;

    public ProductRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public IEnumerable<Product> GetAllProducts()
    {
        var products = new List<Product>();
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand("SELECT Id, Name, Price FROM Products", connection);
        connection.Open();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            products.Add(new Product
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Price = reader.GetInt64(2)
            });
        }
        return products;
    }

    public Product? GetProductById(int id)
    {
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand("SELECT bookcode, bookname, sprice FROM [dbo].[tblbookinf] WHERE bookcode = @Id", connection);
        command.Parameters.AddWithValue("@Id", id);
        connection.Open();
        using var reader = command.ExecuteReader();
        if (reader.Read())
        {
            return new Product
            {
                Id = reader.GetInt64(0),
                Name = reader.GetString(1),
                Price = reader.GetInt64(2)
            };
        }
        return null;
    }

    public void AddProduct(Product product)
    {
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand("INSERT INTO Products (Name, Price) VALUES (@Name, @Price)", connection);
        command.Parameters.AddWithValue("@Name", product.Name);
        command.Parameters.AddWithValue("@Price", product.Price);
        connection.Open();
        command.ExecuteNonQuery();
    }

    public void UpdateProduct(Product product)
    {
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand("UPDATE Products SET Name = @Name, Price = @Price WHERE Id = @Id", connection);
        command.Parameters.AddWithValue("@Id", product.Id);
        command.Parameters.AddWithValue("@Name", product.Name);
        command.Parameters.AddWithValue("@Price", product.Price);
        connection.Open();
        command.ExecuteNonQuery();
    }

    public void DeleteProduct(int id)
    {
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand("DELETE FROM Products WHERE Id = @Id", connection);
        command.Parameters.AddWithValue("@Id", id);
        connection.Open();
        command.ExecuteNonQuery();
    }
}
