using ProductManagement.Data;
using ProductManagement.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductManagement.Services
{
    public class ProductService
    {
        public List<Product> ProductList()
        {
            using(var context = new AppDbContext())
            {
                var products = context.Products.ToList();
                return products;
            }
        }

        public Product GetProducts(int id)
        {
            using(var context = new AppDbContext())
            {
                var product = context.Products.Find(id);
                return product;
            }
        }

        public Product FindProducts(string name)
        {
            using (var context = new AppDbContext())
            {
                return context.Products.Where(p => p.Name == name).FirstOrDefault();
            }
        }

        public void ProductCreate(Product product)
        {
            using (var context = new AppDbContext())
            {
                context.Products.Add(product);
                context.SaveChanges();
            }
        }

        public void ProductUpdate(Product product)
        {
            using (var context = new AppDbContext())
            {
                context.Products.Update(product);
                context.SaveChanges();
            }
        }

        public void ProductDelete(Product product)
        {
            using (var context = new AppDbContext())
            {
                context.Products.Remove(product);
                context.SaveChanges();
            }
        }
    }
}
