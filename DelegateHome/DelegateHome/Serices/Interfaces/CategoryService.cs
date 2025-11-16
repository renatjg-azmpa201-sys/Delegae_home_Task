using System;
using System.Collections.Generic;
using System.Linq;
using DelegateHome.BaseEntity;
using DelegateHome.Exceptions;

namespace DelegateHome.Services
{
    internal class CategoryService : IBaseService<Category>
    {
        private readonly List<Category> _categories = new List<Category>();

        public void Add(Category item)
        {
            try
            {
                _categories.Add(item);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding category: {ex.Message}");
            }
        }

        public void Delete(int id, Func<Category, bool> predicate)
        {
            try
            {
                var category = _categories.FirstOrDefault(predicate);
                if (category == null)
                    throw new NotFoundException("Category not found!");
                _categories.Remove(category);
            }
            catch (NotFoundException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting category: {ex.Message}");
            }
        }

        public List<Category> GetAll()
        {
            return _categories;
        }

        public Category GetById(int id, Func<Category, bool> predicate)
        {
            try
            {
                var category = _categories.FirstOrDefault(predicate);
                if (category == null)
                    throw new NotFoundException("Category not found!");
                return category;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }

        public List<Category> Search(Func<Category, bool> predicate)
        {
            try
            {
                return _categories.Where(predicate).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error searching categories: {ex.Message}");
                return new List<Category>();
            }
        }
    }
}
