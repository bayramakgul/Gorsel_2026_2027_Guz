namespace MauiApp_Hf12_MVVM_Rehber
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            //kişi ekleme/düzenleme sayfasını kaydet
            Routing.RegisterRoute(nameof(Views.KisiEklemeDuzenlemePage), typeof(Views.KisiEklemeDuzenlemePage));
        }
    }
}
