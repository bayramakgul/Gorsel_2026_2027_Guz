namespace MauiApp_Hf13_Firebase.Views;


public partial class RehberPage : ContentPage
{
	public RehberPage()
	{
		InitializeComponent();
    }

	// Sayfa her göründüğünde (oturum açılınca, ekleme/düzenleme sayfasından dönünce)
	// kişileri Firebase'den yeniden oku
	protected override void OnAppearing()
	{
		base.OnAppearing();

		if (BindingContext is ViewModels.RehberViewModel vm)
			vm.YukleCommand.Execute(null);
	}
}