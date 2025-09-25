using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;

namespace Examen_Mvvm.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        [ObservableProperty]
        private string producto1 = string.Empty;

        [ObservableProperty]
        private string producto2 = string.Empty;

        [ObservableProperty]
        private string producto3 = string.Empty;

        [ObservableProperty]
        private string subtotal = "0";

        [ObservableProperty]
        private string descuento = "0%";

        [ObservableProperty]
        private string totalPagar = "0";

        [RelayCommand]
        private void Calcular()
        {
            try
            {
                decimal p1 = string.IsNullOrWhiteSpace(Producto1) ? 0 : decimal.Parse(Producto1);
                decimal p2 = string.IsNullOrWhiteSpace(Producto2) ? 0 : decimal.Parse(Producto2);
                decimal p3 = string.IsNullOrWhiteSpace(Producto3) ? 0 : decimal.Parse(Producto3);

                decimal suma = p1 + p2 + p3;
                Subtotal = suma.ToString("C");

                decimal porcentaje = 0;

                if (suma >= 1000m && suma <= 4999.99m)
                    porcentaje = 10;
                else if (suma >= 5000m && suma <= 9999.99m)
                    porcentaje = 20;
                else if (suma >= 10000m && suma <= 19999.99m)
                    porcentaje = 30;

                Descuento = porcentaje + "%";
                TotalPagar = (suma - (suma * porcentaje / 100)).ToString("C");
            }
            catch
            {
                Subtotal = "Error";
                Descuento = "Error";
                TotalPagar = "Error";
            }
        }

        [RelayCommand]
        private void Limpiar()
        {
            Producto1 = string.Empty;
            Producto2 = string.Empty;
            Producto3 = string.Empty;
            Subtotal = "0";
            Descuento = "0%";
            TotalPagar = "0";
        }
    }
}

