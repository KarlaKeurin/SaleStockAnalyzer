using SaleStockAnalyzer.Models;
using SaleStockAnalyzer.Services.Interfaces;
using System.ComponentModel.Composition;

namespace SaleStockAnalyzer.Services
{
    [Export(typeof(IProductsNotSoldService))]
    public class ProductsNotSoldService : IProductsNotSoldService
    {
        public void ShowProductsNotSold(ProductsModel products)
        {
            ProductsModel productsNotSold = GetProductsNotSold(products);

            Console.WriteLine("\n=========== Products that have not been sold ===========\n");

            ValidateProductList(productsNotSold);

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

            foreach (var product in productsList.Products)
            {
                Console.WriteLine(product + "\n");
            }

            return productsList;
        }

        private void ValidateProductList(ProductsModel products)
        {
            ProductsModel productsNotSold = GetProductsNotSold(products);

            if (productsNotSold.Products.Count == 0)
            {
                Console.WriteLine("Every product has sales.");
            }
        }
    }
}