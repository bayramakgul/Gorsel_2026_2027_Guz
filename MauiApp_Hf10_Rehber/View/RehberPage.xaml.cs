using MauiApp_Hf10_Rehber.Model;
using MauiApp_Hf10_Rehber.ViewModel;

using System.Runtime.Intrinsics.X86;

namespace MauiApp_Hf10_Rehber.View;

public partial class RehberPage : ContentPage
{
	public RehberPage()
	{
		InitializeComponent();
        vm = new RehberPageViewModel();
        BindingContext = vm;
        RehberCollection.ItemsSource = vm.Kisiler;
    }

    public RehberPageViewModel vm { get; set; }

    private void ToolbarItem_Clicked(object sender, EventArgs e)
    {
        KisiDuzenlemePage page = new KisiDuzenlemePage() { OnKisiAdded = AddKisi };
        Navigation.PushModalAsync(page);
    }

    void AddKisi(KisiKayit kisi)
    {
        vm.Kisiler.Add(kisi);
    }

    void EditKisi(KisiKayit kisi)
    {
        var existingKisi = vm.Kisiler.FirstOrDefault(k => k.Id == kisi.Id);
        if (existingKisi != null)
        {
            existingKisi.Ad = kisi.Ad;
            existingKisi.Soyad = kisi.Soyad;
            existingKisi.Telefon = kisi.Telefon;
            existingKisi.Email = kisi.Email;
            existingKisi.Resim = kisi.Resim;
        }
    }

    private void DuzenleButton_Clicked(object sender, EventArgs e)
    {
        var kisiId = (sender as ImageButton)?.CommandParameter as string;
        var kisi = vm.Kisiler.FirstOrDefault(k => k.Id == kisiId);
        KisiDuzenlemePage page = new KisiDuzenlemePage(kisi) { OnKisiEdited = EditKisi };
        Navigation.PushModalAsync(page);

    }

    private void SilButton_Clicked(object sender, EventArgs e)
    {
        var kisiId = (sender as ImageButton)?.CommandParameter as string;
        var kisi = vm.Kisiler.FirstOrDefault(k => k.Id == kisiId);
        vm.Kisiler.Remove(kisi);
    }
}