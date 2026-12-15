namespace MauiApp_Hf13_Firebase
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
