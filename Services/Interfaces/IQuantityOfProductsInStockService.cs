using SaleStockAnalyzer.Models;

namespace SaleStockAnalyzer.Services.Interfaces
{
    public interface IQuantityOfProductsInStockService
    {
        void ShowQuantityOfProductsInStock(ProductsModel products);
    }
}