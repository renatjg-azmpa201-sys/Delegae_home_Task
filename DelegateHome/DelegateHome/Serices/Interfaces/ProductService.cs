using System;
using System.Collections.Generic;
using System.Linq;
using DelegateHome.BaseEntity;
using DelegateHome.Exceptions;

namespace DelegateHome.Services
{
    internal class ProductService : IBaseService<Product>
    {
        private readonly List<Product> _products = new List<Product>();

        public void Add(Product item)
        {
            try
            {
                _products.Add(item);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding product: {ex.Message}");
            }
        }

        public void Delete(int id, Func<Product, bool> predicate)
        {
            try
            {
                var product = _products.FirstOrDefault(predicate);
                if (product == null)
                    throw new NotFoundException("Product not found!");
                _products.Remove(product);
            }
            catch (NotFoundException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting product: {ex.Message}");
            }
        }

        public List<Product> GetAll()
        {
            return _products;
        }

        public Product GetById(int id, Func<Product, bool> predicate)
        {
            try
            {
                var product = _products.FirstOrDefault(predicate);
                if (product == null)
                    throw new NotFoundException("Product not found!");
                return product;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }

        public List<Product> Search(Func<Product, bool> predicate)
        {
            try
            {
                return _products.Where(predicate).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error searching products: {ex.Message}");
                return new List<Product>();
            }
        }

        public List<Product> GetByCategoryId(int categoryId)
        {
            try
            {
                return _products.Where(p => p.CategoryId == categoryId).ToList();
            }
            catch
            {
                return new List<Product>();
            }
        }
    }
}
