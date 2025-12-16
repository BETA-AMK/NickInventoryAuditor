using Microsoft.Data.SqlClient;
using NickInventoryAuditor.DataAccess.Models;
using System.Data;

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
                Scode = reader.GetInt32(0),
                Name = reader.GetString(1),
                Price = reader.GetInt64(2)
            });
        }
        return products;
    }

    public List<int> GetAllStores()
    {
        var stores = new List<int>();

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand("SELECT s_code FROM [dbo].[tblstoreinf]", connection);
        connection.Open();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            stores.Add(reader.GetInt32(0));
        }
        return stores;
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
        command.Parameters.AddWithValue("@Id", product.Scode);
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

    /// <summary>
    /// returns types of inputed code.
    /// </summary>
    /// <param name="code"></param>
    /// <returns>barcode, pcode, nvalid</returns>
    public string IdentifyCodeType(long code)
    {
        if (code.ToString().Length >= 13) return "barcode";
        else if (code.ToString().Length >= 3 && code.ToString().Length <= 6) return "pcode";
        else return "nvalid";
    }

    //---------------
    public Product? GetProductById(long id, int storeId)
    {
        try
        {
            string query = @"SELECT s_code, bookcode, bookname, sprice, ts.quantity, tbi.location, publisher, barcode FROM [dbo].[tblbookinf] AS tbi
                                                JOIN [dbo].[tblstore] AS ts ON tbi.s_code = ts.s_code_book
                                                WHERE bookcode = @Id";
            string storeCondition = " AND ts.s_code_store = @StoreId";
            if (storeId != -1) { query += storeCondition; }
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Id", id);
            command.Parameters.AddWithValue("@StoreId", storeId);
            connection.Open();
            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                return new Product
                {
                    Scode = reader.GetInt64(0),
                    ProductCode = reader.GetInt64(1),
                    Name = reader.GetString(2),
                    Price = reader.GetInt64(3),
                    Quantity = Convert.ToInt32(reader.GetValue(4)),
                    Location = reader.GetString(5),
                    Supplier = reader.GetString(6),
                    Barcode = reader.GetString(7)
                };
            }
            return null;
        }
        catch
        {
            return null;
        }
    }

    public Product? GetProductByBarcode(long barcode, int storeId)
    {
        try
        {
            var barcodeStr = barcode.ToString();
            string query = @"SELECT s_code, bookcode, bookname, sprice, ts.quantity, tbi.location, publisher, barcode FROM [dbo].[tblbookinf] AS tbi
                                                JOIN [dbo].[tblstore] AS ts ON tbi.s_code = ts.s_code_book
                                                WHERE barcode = @Barcode";
            string storeCondition = " AND ts.s_code_store = @StoreId";
            if (storeId != -1) { query += storeCondition; }
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Barcode", barcodeStr);
            command.Parameters.AddWithValue("@StoreId", storeId);
            connection.Open();
            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                return new Product
                {
                    Scode = reader.GetInt64(0),
                    ProductCode = reader.GetInt64(1),
                    Name = reader.GetString(2),
                    Price = reader.GetInt64(3),
                    Quantity = Convert.ToInt32(reader.GetValue(4)),
                    Location = reader.GetString(5),
                    Supplier = reader.GetString(6),
                    Barcode = reader.GetString(7)
                };
            }
            return null;
        }
        catch
        {
            return null;
        }
    }

    public Product? GetProductByBarcode(long barcode)
    {
        try
        {
            var barcodeStr = barcode.ToString();
            using var connection = new SqlConnection(_connectionString);

            using var command = new SqlCommand(@"SELECT s_code, bookcode, bookname, sprice, tbi.location, publisher, barcode FROM [dbo].[tblbookinf] AS tbi
                                                WHERE barcode = @Barcode", connection);
            command.Parameters.AddWithValue("@Barcode", barcodeStr);
            connection.Open();
            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                return new Product
                {
                    Scode = reader.GetInt64(0),
                    ProductCode = reader.GetInt64(1),
                    Name = reader.GetString(2),
                    Price = reader.GetInt64(3),
                    Location = reader.GetString(4),
                    Supplier = reader.GetString(5),
                    Barcode = reader.GetString(6)
                };
            }
            return null;
        }
        catch
        {
            return null;
        }
    }

    public bool UpdateProductLocationByBarcode(long barcode, string location)
    {
        try
        {
            var product = GetProductByBarcode(barcode);

            if (product != null)
            {
                var barcodeStr = barcode.ToString();
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand(@"UPDATE [dbo].[tblbookinf] SET location = @Location WHERE barcode = @Barcode", connection);
                command.Parameters.AddWithValue("@Barcode", barcodeStr);
                command.Parameters.AddWithValue("@Location", location);
                connection.Open();
                var rowsEffected = command.ExecuteNonQuery();

                if (rowsEffected > 0) return true;
            }

            return false;
        }
        catch
        {
            return false;
        }
    }

    public bool UpdateProductLocationById(long id, string location)
    {
        try
        {
            var product = GetProductById(id, -1);

            if (product != null)
            {
                var idStr = id.ToString();
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand(@"UPDATE [dbo].[tblbookinf] SET location = @Location WHERE bookcode = @Id", connection);
                command.Parameters.AddWithValue("@Id", idStr);
                command.Parameters.AddWithValue("@Location", location);
                connection.Open();
                var rowsEffected = command.ExecuteNonQuery();

                if (rowsEffected > 0) return true;
            }

            return false;
        }
        catch
        {
            return false;
        }
    }

    public void InsertProductIntoAnbar(Product product, int count, int storeId, int stageNum)
    {
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(@"INSERT INTO [dbo].[tblanbar] (s_code_book, bookcode, bookname, s_code_store, quantity, level_)
                                            VALUES (@SCode, @ProductCode, @Name, @StoreId, @Count, @Stage)", connection);
        command.Parameters.AddWithValue("@SCode", product.Scode);
        command.Parameters.AddWithValue("@ProductCode", product.ProductCode);
        command.Parameters.AddWithValue("@Name", product.Name);
        command.Parameters.AddWithValue("@StoreId", storeId);
        command.Parameters.AddWithValue("@Count", count);
        command.Parameters.AddWithValue("@Stage", stageNum);
        connection.Open();
        command.ExecuteNonQuery();
    }

}
