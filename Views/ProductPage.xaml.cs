using ListaZakupow.Controllers;
using ListaZakupow.Models;

namespace ListaZakupow.Views;

public partial class ProductPage : ContentPage
{
    ProductsController controller;

    public ProductPage()
    {
        InitializeComponent();

        controller = new ProductsController();

        BindingContext = controller;
    }

    protected override void OnAppearing()
    {
        controller.LoadCategories();
        controller.LoadProducts();

        if (StoreFilterPicker.SelectedIndex > 0)
        {
            controller.ShowStoreProducts(
                StoreFilterPicker.SelectedItem.ToString()
            );
        }
    }

    private void AddCategory_Clicked(object sender, EventArgs e)
    {
        string name = CategoryNameEntry.Text?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(name))
        {
            return;
        }

        if (controller.Categories.Any(category =>
            category.Name.Equals(
                name,
                StringComparison.OrdinalIgnoreCase)))
        {
            return;
        }

        Category category = new Category()
        {
            Name = name
        };

        controller.AddCategory(category);

        CategoryNameEntry.Text = "";
    }

    private void Add_Clicked(object sender, EventArgs e)
    {
        if (CategoryPicker.SelectedItem == null || StorePicker.SelectedItem == null)
        {
            return;
        }

        Category category = (Category)CategoryPicker.SelectedItem;

        string name = NameEntry.Text?.Trim() ?? "";
        string unit = UnitEntry.Text?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(unit))
        {
            return;
        }

        double quantity = 0;

        if (!string.IsNullOrWhiteSpace(QuantityEntry.Text) && (!double.TryParse(QuantityEntry.Text, out quantity) || quantity < 0))
        {
            return;
        }

        Product product = new Product()
        {
            Name = name,
            Unit = unit,
            Quantity = quantity,
            IsBought = false,
            CategoryName = category.Name,
            Store = StorePicker.SelectedItem?.ToString() ?? ""
        };

        controller.AddProduct(product);

        if (StoreFilterPicker.SelectedIndex > 0)
        {
            controller.ShowStoreProducts(
                StoreFilterPicker.SelectedItem.ToString()
            );
        }

        NameEntry.Text = "";
        UnitEntry.Text = "";
        QuantityEntry.Text = "";

        StorePicker.SelectedIndex = -1;
    }

    private void ProductChanged(object sender, EventArgs e)
    {
        ProductView productView = (ProductView)sender;

        Product product = (Product)productView.BindingContext;

        controller.SaveProduct(product);

        Dispatcher.Dispatch(() =>
        {
            controller.SortProducts(product);
        });
    }


    private void ProductDeleted(object sender, EventArgs e)
    {
        ProductView productView = (ProductView)sender;

        Product product = (Product)productView.BindingContext;

        Dispatcher.Dispatch(() =>
        {
            controller.DeleteProduct(product);
        });
    }


    private void StoreFilter_Changed(object sender, EventArgs e)
    {
        if (StoreFilterPicker.SelectedIndex <= 0)
        {
            CategoriesCollection.IsVisible = true;
            StoreCollection.IsVisible = false;
        }
        else
        {
            string store = StoreFilterPicker.SelectedItem.ToString();

            controller.ShowStoreProducts(store);

            CategoriesCollection.IsVisible = false;
            StoreCollection.IsVisible = true;
        }
    }
}
