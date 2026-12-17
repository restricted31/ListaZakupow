using ListaZakupow.Models;

namespace ListaZakupow.Views;

public partial class ProductView : ContentView
{
    public event EventHandler? ProductChanged;
    public event EventHandler? ProductDeleted;

    public ProductView()
    {
        InitializeComponent();
    }

    private void Plus_Clicked(object sender, EventArgs e)
    {
        if (BindingContext is not Product product)
            return;

        product.Quantity++;

        ProductChanged?.Invoke(this, EventArgs.Empty);
    }

    private void Minus_Clicked(object sender, EventArgs e)
    {
        if (BindingContext is not Product product)
            return;

        if (product.Quantity > 0)
        {
            product.Quantity--;

            ProductChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    private void Quantity_Completed(object sender, EventArgs e)
    {
        if (BindingContext is not Product product)
            return;

        Entry entry = (Entry)sender;

        if (double.TryParse(entry.Text, out double quantity)
            && quantity >= 0)
        {
            product.Quantity = quantity;

            ProductChanged?.Invoke(this, EventArgs.Empty);
        }
        else
        {
            entry.Text = product.Quantity.ToString();
        }
    }

    private void Bought_CheckedChanged(object sender, CheckedChangedEventArgs e)
    {
        if (BindingContext is not Product product)
            return;

        if (product.IsBought == e.Value)
            return;

        product.IsBought = e.Value;

        ProductChanged?.Invoke(this, EventArgs.Empty);
    }

    private void Delete_Clicked(object sender, EventArgs e)
    {
        ProductDeleted?.Invoke(this, EventArgs.Empty);
    }

    private void Optional_CheckedChanged(object sender, CheckedChangedEventArgs e)
    {
        if (BindingContext is not Product product)
            return;

        if (product.IsOptional == e.Value)
            return;

        product.IsOptional = e.Value;

        ProductChanged?.Invoke(this, EventArgs.Empty);
    }
}
