using System.Collections.ObjectModel;
using System.Text.Json.Serialization;

namespace ListaZakupow.Models
{
    internal class Category
    {
        [JsonIgnore]
        public string Filename { get; set; } = "";

        public string Name { get; set; } = "";

        [JsonIgnore]
        public ObservableCollection<Product> Products { get; set; } = new();
    }
}