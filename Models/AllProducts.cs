using System.Collections.ObjectModel;

namespace ListaZakupow.Models
{
    internal class AllProducts
    {
        public ObservableCollection<Product> Products
        { get; set; } = new();
    }
}