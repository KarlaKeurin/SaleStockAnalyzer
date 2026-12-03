using SaleStockAnalyzer.Models;
using SaleStockAnalyzer.Services.Interfaces;
using System.ComponentModel.Composition;

namespace SaleStockAnalyzer.Services
{
    [Export(typeof(IProductsNotSoldService))]
    public class ProductsNotSoldService : IProductsNotSoldService
    {
        public void ShowProductsNotSoldService(ProductsModel products)
        {
            ProductsModel productsNotSold = GetProductsNotSold(products);

            Console.WriteLine("\n=========== Products that have not been sold ===========\n");

            if (productsNotSold.Products.Count == 0)
            {
                Console.WriteLine("Every product has sales.");
            }

            foreach (var product in productsNotSold.Products)
            {
                Console.WriteLine(product + "\n");
            }
        }

        private ProductsModel GetProductsNotSold(ProductsModel products)
        {
            ProductsModel productsList = new ProductsModel();

            foreach (ProductModel product in products.Products)
            {
                int soldQuantity = product.SalesInformation.SoldQuantity;

                if (soldQuantity == 0)
                {
                    productsList.Products.Add(product);
                }
            }

            return productsList;
        }
    }
}