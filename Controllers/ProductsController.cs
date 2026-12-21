
using ListaZakupow.Models;
using System.Collections.ObjectModel;
using System.Text.Json;

namespace ListaZakupow.Controllers
{
    internal class ProductsController
    {
        private AllCategories allCategories = new();
        private AllProducts allProducts = new();

        public ObservableCollection<Category> Categories
            => allCategories.Categories;

        public ObservableCollection<Product> Products
            => allProducts.Products;

        public ObservableCollection<Product> StoreProducts
        { get; set; } = new();

        public ProductsController()
        {
            LoadCategories();
            LoadProducts();
        }

        public void LoadCategories()
        {
            Categories.Clear();

            string appDataPath = FileSystem.AppDataDirectory;

            IEnumerable<Category> categories = Directory
                .EnumerateFiles(appDataPath, "*.category.json")
                .Select(filename =>
                {
                    Category category = JsonSerializer.Deserialize<Category>(
                        File.ReadAllText(filename)
                    );

                    category.Filename = filename;
                    return category;
                })
                .OrderBy(category => category.Name);

            foreach (Category category in categories)
            {
                Categories.Add(category);
            }
        }

        public void LoadProducts()
        {
            Products.Clear();

            foreach (Category category in Categories)
            {
                category.Products.Clear();
            }

            string appDataPath = FileSystem.AppDataDirectory;

            IEnumerable<Product> products = Directory
                .EnumerateFiles(appDataPath, "*.product.json")
                .Select(filename =>
                {
                    Product product = JsonSerializer.Deserialize<Product>(
                        File.ReadAllText(filename)
                    );

                    product.Filename = filename;
                    return product;
                });

            foreach (Product product in products)
            {
                Products.Add(product);

                Category category = Categories
                    .FirstOrDefault(category =>
                        category.Name == product.CategoryName);

                if (category != null)
                {
                    category.Products.Add(product);
                }
            }

            foreach (Category category in Categories)
            {
                SortProducts(category);
            }
        }

        public void AddCategory(Category category)
        {
            string appDataPath = FileSystem.AppDataDirectory;

            string randomFileName =
                $"{Path.GetRandomFileName()}.category.json";

            category.Filename =
                Path.Combine(appDataPath, randomFileName);

            string json = JsonSerializer.Serialize(category);

            File.WriteAllText(category.Filename, json);

            Categories.Add(category);
        }

        public void AddProduct(Product product)
        {
            string appDataPath = FileSystem.AppDataDirectory;

            string randomFileName =
                $"{Path.GetRandomFileName()}.product.json";

            product.Filename =
                Path.Combine(appDataPath, randomFileName);

            SaveProduct(product);

            Products.Add(product);

            Category category = Categories
                .FirstOrDefault(category =>
                    category.Name == product.CategoryName);

            if (category != null)
            {
                category.Products.Add(product);
                SortProducts(category);
            }
        }

        public void SaveProduct(Product product)
        {
            string json = JsonSerializer.Serialize(product);

            File.WriteAllText(product.Filename, json);
        }

        public void DeleteProduct(Product product)
        {
            File.Delete(product.Filename);

            Products.Remove(product);
            StoreProducts.Remove(product);

            Category category = Categories
                .FirstOrDefault(category =>
                    category.Name == product.CategoryName);

            if (category != null)
            {
                category.Products.Remove(product);
            }
        }

        public void SortProducts(Product product)
        {
            Category category = Categories
                .FirstOrDefault(category =>
                    category.Name == product.CategoryName);

            if (category != null)
            {
                SortProducts(category);
            }
        }

        private void SortProducts(Category category)
        {
            List<Product> products = category.Products
                .OrderBy(product => product.IsBought)
                .ToList();

            for (int i = 0; i < products.Count; i++)
            {
                int currentIndex =
                    category.Products.IndexOf(products[i]);

                if (currentIndex != i)
                {
                    category.Products.Move(currentIndex, i);
                }
            }
        }

        public void ShowStoreProducts(string store)
        {
            StoreProducts.Clear();

            foreach (Category category in Categories)
            {
                foreach (Product product in category.Products)
                {
                    if (product.Store == store)
                    {
                        StoreProducts.Add(product);
                    }
                }
            }
        }
    }
}
