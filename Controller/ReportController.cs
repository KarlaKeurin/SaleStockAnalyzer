using SaleStockAnalyzer.Models;
using SaleStockAnalyzer.Services.Interfaces;
using System.ComponentModel.Composition;
using SaleStockAnalyzer.Enum;

namespace SaleStockAnalyzer.Controller
{
    public class ReportController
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

        public void ReportGeneration(ProductsModel products, int option)
        {
            switch ((MenuOptionsEnum)option)
            {
                case MenuOptionsEnum.QuantityOfProductsInStock:
                    QuantityOfProductsInStockService.ShowQuantityOfProductsInStock(products);
                    break;

                case MenuOptionsEnum.TotalSalesValueOfProductsInStock:
                    TotalSalesValueOfProductsInStockService.ShowTotalSalesValueOfProductsInStock(products);
                    break;

                case MenuOptionsEnum.BestSellingProduct:
                    BestSellingProductService.ShowBestSellingProduct(products);
                    break;

                case MenuOptionsEnum.MostProfitableProduct:
                    MostProfitableProductService.ShowMostProfitableProduct(products);
                    break;

                case MenuOptionsEnum.ProductsThatHaveNotBeenSold:
                    ProductsNotSoldService.ShowProductsNotSold(products);
                    break;

                case MenuOptionsEnum.OutOfStockProducts:
                    OutOfStockProductsService.ShowOutOfStockProducts(products);
                    break;

                case MenuOptionsEnum.ExecuteAllOptions:
                    QuantityOfProductsInStockService.ShowQuantityOfProductsInStock(products);
                    TotalSalesValueOfProductsInStockService.ShowTotalSalesValueOfProductsInStock(products);
                    BestSellingProductService.ShowBestSellingProduct(products);
                    MostProfitableProductService.ShowMostProfitableProduct(products);
                    ProductsNotSoldService.ShowProductsNotSold(products);
                    OutOfStockProductsService.ShowOutOfStockProducts(products);
                    break;

                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }
        }
    }
}