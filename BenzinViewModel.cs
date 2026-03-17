using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace benzinar
{
    public partial class BenzinViewModel : ObservableObject
    {
        public string CarName { get; } = "Toyota Corolla";

        [ObservableProperty]
        private double fogyasztas;

        [ObservableProperty]
        private double benzinar;

        private string koltseg;
        public string Koltseg
        {
            get => koltseg;
            set => SetProperty(ref koltseg, value);
        }

        [RelayCommand]
        private void Calculate()
        {
            double eredmeny = Fogyasztas * Benzinar;
            Koltseg = $"{eredmeny} Ft";
        }
    }
}