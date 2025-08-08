using EFCoreCodeFirstDemo;
using EFCoreCodeFirstDemo.Models;
using Microsoft.EntityFrameworkCore;

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n--- MENU ---");
            Console.WriteLine("1. Create Category");
            Console.WriteLine("2. Read Categories");
            Console.WriteLine("3. Update Category");
            Console.WriteLine("4. Delete Category");
            Console.WriteLine("5. Create Product");
            Console.WriteLine("6. Read Products");
            Console.WriteLine("7. Update Product");
            Console.WriteLine("8. Delete Product");
            Console.WriteLine("9. Exit");
            Console.Write("Select option: ");

            var option = Console.ReadLine();

            switch (option)
            {
                case "1": CreateCategory(); break;
                case "2": ReadCategories(); break;
                case "3": UpdateCategory(); break;
                case "4": DeleteCategory(); break;
                case "5": CreateProduct(); break;
                case "6": ReadProducts(); break;
                case "7": UpdateProduct(); break;
                case "8": DeleteProduct(); break;
                case "9": return;
                default: Console.WriteLine("Invalid option."); break;
            }
        }
    }

    static void CreateCategory()
    {
        Console.Write("Enter category name: ");
        string name = Console.ReadLine();

        using var db = new AppDbContext();
        db.Categories.Add(new Category { Name = name });
        db.SaveChanges();
        Console.WriteLine("Category added.");
    }

    static void ReadCategories()
    {
        using var db = new AppDbContext();
        var categories = db.Categories.ToList();
        foreach (var cat in categories)
        {
            Console.WriteLine($"{cat.CategoryId}: {cat.Name}");
        }
    }

    static void UpdateCategory()
    {
        Console.Write("Enter category ID to update: ");
        int id = int.Parse(Console.ReadLine());

        using var db = new AppDbContext();
        var category = db.Categories.Find(id);
        if (category == null)
        {
            Console.WriteLine("Not found.");
            return;
        }

        Console.Write("Enter new name: ");
        category.Name = Console.ReadLine();
        db.SaveChanges();
        Console.WriteLine("Updated.");
    }

    static void DeleteCategory()
    {
        Console.Write("Enter category ID to delete: ");
        int id = int.Parse(Console.ReadLine());

        using var db = new AppDbContext();
        var category = db.Categories.Find(id);
        if (category == null)
        {
            Console.WriteLine("Not found.");
            return;
        }

        db.Categories.Remove(category);
        db.SaveChanges();
        Console.WriteLine("Deleted.");
    }

    static void CreateProduct()
    {
        Console.Write("Enter product name: ");
        string name = Console.ReadLine();
        Console.Write("Enter price: ");
        decimal price = decimal.Parse(Console.ReadLine());
        Console.Write("Enter category ID: ");
        int categoryId = int.Parse(Console.ReadLine());

        using var db = new AppDbContext();
        db.Products.Add(new Product { Name = name, Price = price, CategoryId = categoryId });
        db.SaveChanges();
        Console.WriteLine("Product added.");
    }

    static void ReadProducts()
    {
        using var db = new AppDbContext();
        var products = db.Products.Include(p => p.Category).ToList();
        foreach (var p in products)
        {
            Console.WriteLine($"{p.ProductId}: {p.Name} - {p.Price:C} (Category: {p.Category?.Name})");
        }
    }

    static void UpdateProduct()
    {
        Console.Write("Enter product ID to update: ");
        int id = int.Parse(Console.ReadLine());

        using var db = new AppDbContext();
        var product = db.Products.Find(id);
        if (product == null)
        {
            Console.WriteLine("Not found.");
            return;
        }

        Console.Write("Enter new name: ");
        product.Name = Console.ReadLine();
        Console.Write("Enter new price: ");
        product.Price = decimal.Parse(Console.ReadLine());
        Console.Write("Enter new category ID: ");
        product.CategoryId = int.Parse(Console.ReadLine());

        db.SaveChanges();
        Console.WriteLine("Updated.");
    }

    static void DeleteProduct()
    {
        Console.Write("Enter product ID to delete: ");
        int id = int.Parse(Console.ReadLine());

        using var db = new AppDbContext();
        var product = db.Products.Find(id);
        if (product == null)
        {
            Console.WriteLine("Not found.");
            return;
        }

        db.Products.Remove(product);
        db.SaveChanges();
        Console.WriteLine("Deleted.");
    }
}
