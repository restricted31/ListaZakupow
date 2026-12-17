
using System.ComponentModel;

namespace ListaZakupow.Models
{
    internal class Product : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        public string Filename { get; set; } = "";
        public string Name { get; set; } = "";
        public string Unit { get; set; } = "";
        public string CategoryName { get; set; } = "";
        public string Store { get; set; } = "";

        private double quantity;

        public double Quantity
        {
            get
            {
                return quantity;
            }

            set
            {
                quantity = value;

                PropertyChanged?.Invoke(
                    this,
                    new PropertyChangedEventArgs(nameof(Quantity))
                );
            }
        }

        private bool isBought;

        public bool IsBought
        {
            get
            {
                return isBought;
            }

            set
            {
                isBought = value;

                PropertyChanged?.Invoke(
                    this,
                    new PropertyChangedEventArgs(nameof(IsBought))
                );
            }
        }

        private bool isOptional;

        public bool IsOptional
        {
            get
            {
                return isOptional;
            }

            set
            {
                isOptional = value;

                PropertyChanged?.Invoke(
                    this,
                    new PropertyChangedEventArgs(nameof(IsOptional))
                );
            }
        }
    }
}
