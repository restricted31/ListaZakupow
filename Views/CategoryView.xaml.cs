namespace ListaZakupow.Views;

public partial class CategoryView : ContentView
{
    public event EventHandler ProductChanged;
    public event EventHandler ProductDeleted;

    private bool isExpanded = false;

    public CategoryView()
    {
        InitializeComponent();
    }

    private void Expand_Clicked(object sender, EventArgs e)
    {
        isExpanded = !isExpanded;

        ProductsLayout.IsVisible = isExpanded;

        if (isExpanded)
        {
            ExpandButton.Text = "Zwiń";
        }
        else
        {
            ExpandButton.Text = "Rozwiń";
        }
    }

    private void ProductChanged_Event(object sender, EventArgs e)
    {
        ProductChanged?.Invoke(
            sender,
            EventArgs.Empty
        );
    }

    private void ProductDeleted_Event(object sender, EventArgs e)
    {
        ProductDeleted?.Invoke(
            sender,
            EventArgs.Empty
        );
    }
}