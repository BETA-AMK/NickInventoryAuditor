using NickInventoryAuditor.DataAccess.Models;

namespace NickInventoryAuditor.DataAccess.Repositories;

public interface IProductRepository
{
    IEnumerable<Product> GetAllProducts();
    List<int> GetAllStores();
    string IdentifyCodeType(long code);
    Product? GetProductById(long id, int storeId);
    Product? GetProductByBarcode(long barcode, int storeId);
    bool UpdateProductLocationByBarcode(long barcode, string location);
    bool UpdateProductLocationById(long id, string location);
    void AddProduct(Product product);
    void UpdateProduct(Product product);
    void DeleteProduct(int id);
    void InsertProductIntoAnbar(Product product, int count, int storeId, int stageNum);
}
