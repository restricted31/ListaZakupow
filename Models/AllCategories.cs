using System.Collections.ObjectModel;

namespace ListaZakupow.Models
{
    internal class AllCategories
    {
        public ObservableCollection<Category> Categories
        { get; set; } = new();
    }
}