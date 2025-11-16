using System;
using DelegateHome.BaseEntity;
using DelegateHome.Services;

namespace DelegateHome
{
    internal class Program
    {
        static void Main()
        {
            var categoryService = new CategoryService();
            var productService = new ProductService();

            while (true)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("===== MAIN MENU =====");
                Console.ResetColor();
                Console.WriteLine("1. Categories");
                Console.WriteLine("2. Products");
                Console.WriteLine("3. Exit");
                Console.Write("Choose an option: ");

                string mainChoice = Console.ReadLine();

                switch (mainChoice)
                {
                    case "1":
                        CategoryMenu(categoryService);
                        break;
                    case "2":
                        if (categoryService.GetAll().Count == 0)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Please add at least one Category before adding Products!");
                            Console.ResetColor();
                            Console.WriteLine("Press Enter to continue...");
                            Console.ReadLine();
                        }
                        else
                        {
                            ProductMenu(productService, categoryService);
                        }
                        break;
                    case "3":
                        return;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Invalid option! Press Enter to continue...");
                        Console.ResetColor();
                        Console.ReadLine();
                        break;
                }
            }
        }

        static void CategoryMenu(CategoryService service)
        {
            while (true)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("===== CATEGORY MENU =====");
                Console.ResetColor();
                Console.WriteLine("1. Show all Categories");
                Console.WriteLine("2. Add Category");
                Console.WriteLine("3. Delete Category");
                Console.WriteLine("4. Search Category by Name");
                Console.WriteLine("5. Back to Main Menu");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            Console.ForegroundColor = ConsoleColor.Green;
                            service.GetAll().ForEach(c => Console.WriteLine($"{c.Id} - {c.Name}"));
                            Console.ResetColor();
                            break;
                        case "2":
                            Console.Write("Enter Category Name: ");
                            string name = Console.ReadLine();
                            service.Add(new Category(name));
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine("Category added!");
                            Console.ResetColor();
                            break;
                        case "3":
                            Console.Write("Enter Category Id to Delete: ");
                            int delId = int.Parse(Console.ReadLine());
                            service.Delete(delId, c => c.Id == delId);
                            break;
                        case "4":
                            Console.Write("Enter Name to Search: ");
                            string search = Console.ReadLine();
                            service.Search(c => c.Name.Contains(search, StringComparison.OrdinalIgnoreCase))
                                   .ForEach(c => Console.WriteLine($"{c.Id} - {c.Name}"));
                            break;
                        case "5":
                            return;
                        default:
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Invalid option!");
                            Console.ResetColor();
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Error: {ex.Message}");
                    Console.ResetColor();
                }

                Console.WriteLine("Press Enter to continue...");
                Console.ReadLine();
            }
        }

        static void ProductMenu(ProductService productService, CategoryService categoryService)
        {
            while (true)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("===== PRODUCT MENU =====");
                Console.ResetColor();
                Console.WriteLine("1. Show all Products");
                Console.WriteLine("2. Add Product");
                Console.WriteLine("3. Delete Product");
                Console.WriteLine("4. Search Product by Color");
                Console.WriteLine("5. Back to Main Menu");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            Console.ForegroundColor = ConsoleColor.Green;
                            productService.GetAll().ForEach(p =>
                                Console.WriteLine($"{p.Id} - {p.Name} - {p.Color} - CategoryId: {p.CategoryId}")
                            );
                            Console.ResetColor();
                            
                            break;
                        case "2":
                            Console.WriteLine("Select a Category for this Product:");
                            categoryService.GetAll().ForEach(c => Console.WriteLine($"{c.Id} - {c.Name}"));
                            Console.Write("Enter Category Id: ");
                            int catId = int.Parse(Console.ReadLine());

                            var category = categoryService.GetById(catId, c => c.Id == catId);
                            if (category == null)
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine("Invalid Category Id!");
                                Console.ResetColor();
                                break;
                            }

                            Console.Write("Enter Product Name: ");
                            string name = Console.ReadLine();
                            Console.Write("Enter Weight: ");
                            double weight = double.Parse(Console.ReadLine());
                            Console.Write("Enter Price: ");
                            decimal price = decimal.Parse(Console.ReadLine());
                            Console.Write("Enter Description: ");
                            string desc = Console.ReadLine();
                            Console.Write("Enter Color: ");
                            string color = Console.ReadLine();

                            productService.Add(new Product(name, weight, price, desc, color, catId));
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine("Product added!");
                            Console.ResetColor();
                            break;
                        case "3":
                            Console.Write("Enter Product Id to Delete: ");
                            int delId = int.Parse(Console.ReadLine());
                            productService.Delete(delId, p => p.Id == delId);
                            break;
                        case "4":
                            Console.Write("Enter Color to Search: ");
                            string search = Console.ReadLine();
                            productService.Search(p => p.Color.Contains(search, StringComparison.OrdinalIgnoreCase))
                                          .ForEach(p => Console.WriteLine($"{p.Id} - {p.Name} - {p.Color} - CategoryId: {p.CategoryId}"));
                            break;
                        case "5":
                            return;
                        default:
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Invalid option!");
                            Console.ResetColor();
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Error: {ex.Message}");
                    Console.ResetColor();
                }

                Console.WriteLine("Press Enter to continue...");
                Console.ReadLine();
            }
        }
    }
}
