using Microsoft.Extensions.DependencyInjection;

namespace MauiApp_Hf12_MVVM_Rehber
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}