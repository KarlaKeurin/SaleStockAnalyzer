using SaleStockAnalyzer.Models;

namespace SaleStockAnalyzer.Services.Interfaces
{
    public interface IOutOfStockProductsService
    {
        void ShowOutOfStockProducts(ProductsModel products);
    }
}