using ProductManagement.Models;
using ProductManagement.Services;
using ProductManagement.Utils;
using System.ComponentModel.Design;

namespace ProductManagement.UI
{
    public class Menu
    {
        public ProductService ProductService { get; set; }
        public Validator Validator { get; set; }

        public Menu()
        {
            ProductService = new ProductService();
            Validator = new Validator();

            ShowMenu();
        }

        public void ShowMenu()
        {
            Console.WriteLine("Welcome");
            Console.WriteLine("Please type number for the action below");
            Console.WriteLine("1. List of Products");
            Console.WriteLine("2. Find Product");
            Console.WriteLine("3. Create new Product");
            Console.WriteLine("4. Update Product");
            Console.WriteLine("5. Remove Product");
            while (true)
            {
                var input = Console.ReadLine();
                switch (input)
                {
                    case "1": List(); break;
                    case "2": Find(); break;
                    case "3": Create(); break;
                    case "4": Update(); break;
                    case "5": Remove(); break;
                    case "help": Help(); break;
                }
            }
        }
        public void Help()
        {
            Console.WriteLine("Please type number for the action below");
            Console.WriteLine("1. List of Products");
            Console.WriteLine("2. Find Product");
            Console.WriteLine("3. Create new Product");
            Console.WriteLine("4. Update Product");
            Console.WriteLine("5. Remove Product");
        }
        public void List()
        {
            Console.WriteLine("*List Product*");
            var products = ProductService.ProductList();
            if (products.Any())
            {
                foreach (var p in products)
                {
                    Console.WriteLine($"{p.Id} - {p.Name} - {p.Price} - {p.Quantity} - {p.Category}");
                }
            }
            else
            {
                Console.WriteLine("No products found.");
            }
            Console.WriteLine("Please type number for the action below");
        }
        public void Create()
        {
            Console.WriteLine("*Add Product*");
            var name = Validator.ReadString("Name");
            var price = Validator.ReadDecimal("Price");
            var quantity = Validator.ReadInt("Quantity");
            Console.WriteLine("For Category please type in number depend on the product like below");
            Console.WriteLine("1. Food");
            Console.WriteLine("2. Electric");
            Console.WriteLine("3. Kitchen");
            var category = Validator.ReadInt("Category: ");
            Product product = new Product() { Name = name, Price = price, Quantity = quantity, Category = category };
            ProductService.ProductCreate(product);
            Console.WriteLine("Product has been added");
            Console.WriteLine("Please type number for the action below");
        }
        public void Find()
        {
            Console.WriteLine("*Find Product*");
            var name = Validator.ReadString("Name");
            var product = ProductService.FindProducts(name);
            if (product != null) Console.WriteLine($"{product}");
            else Console.WriteLine("Not found product");
            Console.WriteLine("Please type number for the action below");
        }
        public void Update()
        {
            Console.WriteLine("*Update Product*");
            var id = Validator.ReadInt("Enter the id of the product you want to update");
            var product = ProductService.GetProducts(id);
            if (product != null)
            {
                Console.WriteLine($"{product}");
                var newName = Validator.ReadString("Please enter the new name: ");
                var newPrice = Validator.ReadDecimal("Please enter the new price: ");
                var newQuantity = Validator.ReadInt("Please enter the new quantity: ");
                Console.WriteLine("For Category please type in number depend on the product like below");
                Console.WriteLine("1. Food");
                Console.WriteLine("2. Electric");
                Console.WriteLine("3. Kitchen");
                var newCategory = Validator.ReadInt("Please enter the new category");
                product.Name = newName;
                product.Price = newPrice;
                product.Quantity = newQuantity;
                product.Category = newCategory;
                ProductService.ProductUpdate(product);
                Console.WriteLine("Product has been updated");

            }
            else Console.WriteLine("Not found product");
            Console.WriteLine("Please type number for the action below");
        }
        public void Remove()
        {
            Console.WriteLine("*Remove Product*");
            var id = Validator.ReadInt("Enter the id of the product you want to delete");
            var product = ProductService.GetProducts(id);
            if (product != null) ProductService.ProductDelete(product);
            else Console.WriteLine("Not found product");
            Console.WriteLine("Please type number for the action below");
        }
    }
}
