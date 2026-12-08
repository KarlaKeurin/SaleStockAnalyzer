using SaleStockAnalyzer.Models;
using SaleStockAnalyzer.Services.Interfaces;
using System.ComponentModel.Composition;

namespace SaleStockAnalyzer.Services
{
    [Export(typeof(IExecuteAllOptionsService))]
    public class ExecuteAllOptionsService : IExecuteAllOptionsService
    {
        [Import]
        public IBestSellingProductService BestSellingProductService { get; set; }

        [Import]
        public IQuantityOfProductsInStockService QuantityOfProductsInStockService { get; set; }

        [Import]
        public ITotalSalesValueOfProductsInStockService TotalSalesValueOfProductsInStockService { get; set; }

        [Import]
        public IMostProfitableProductService MostProfitableProductService { get; set; }

        [Import]
        public IProductsNotSoldService ProductsNotSoldService { get; set; }

        [Import]
        public IOutOfStockProductsService OutOfStockProductsService { get; set; }

        public void ShowAllOptions(ProductsModel products)
        {
            QuantityOfProductsInStockService.ShowQuantityOfProductsInStock(products);
            TotalSalesValueOfProductsInStockService.ShowTotalSalesValueOfProductsInStock(products);
            BestSellingProductService.ShowBestSellingProduct(products);
            MostProfitableProductService.ShowMostProfitableProduct(products);
            ProductsNotSoldService.ShowProductsNotSold(products);
            OutOfStockProductsService.ShowOutOfStockProducts(products);
        }
    }
}