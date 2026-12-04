using SaleStockAnalyzer.Models;
using SaleStockAnalyzer.Services.Interfaces;
using System.ComponentModel.Composition;

namespace SaleStockAnalyzer.Services
{
    [Export(typeof(IOutOfStockProductsService))]
    public class OutOfStockProductsService : IOutOfStockProductsService
    {
        public void ShowOutOfStockProducts(ProductsModel products)
        {
            ProductsModel outOfStockProducts = GetOutOfStockProducts(products);

            Console.WriteLine("\n=========== Out-of-stock products ===========\n");

            ValidateProductList(outOfStockProducts);

            foreach (var product in outOfStockProducts.Products)
            {
                Console.WriteLine(product + "\n");
            }
        }

        private ProductsModel GetOutOfStockProducts(ProductsModel products)
        {
            ProductsModel productsList = new ProductsModel();

            foreach (ProductModel product in products.Products)
            {
                int inStockQuantity = product.SalesInformation.InStockQuantity;

                if (inStockQuantity == 0)
                {
                    productsList.Products.Add(product);
                }
            }

            return productsList;
        }

        private void ValidateProductList(ProductsModel products)
        {
            ProductsModel outOfStockProducts = GetOutOfStockProducts(products);

            if (outOfStockProducts.Products.Count == 0)
            {
                Console.WriteLine("No products are out-of-stock.");
            }
        }
    }
}