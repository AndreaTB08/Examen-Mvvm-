using Microsoft.Maui.Controls;

namespace Examen_Mvvm
{
    public partial class App : Application
    {
        public App()
        {
#if WINDOWS
            Microsoft.Maui.Controls.Xaml.Extensions.LoadFromXaml(this, typeof(App));
#endif
            // InitializeComponent(); // Elimina o comenta esta línea si no tienes App.xaml
            MainPage = new AppShell(); // Arranca la app con AppShell
        }
    }
}
