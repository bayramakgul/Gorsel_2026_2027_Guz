using MauiApp_Hf12_MVVM_Rehber.Models;

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows.Input;

namespace MauiApp_Hf12_MVVM_Rehber.ViewModels
{
    public class RehberViewModel
    {
        public ObservableCollection<KisiKayit> Kisiler { get; set; }
        = new()
        {
            new KisiKayit { Ad = "Ahmet", Soyad = "Yılmaz", Telefon = "1234567890", Mail = "ahmet.yilmaz@example.com" },
            new KisiKayit { Ad = "Ayşe", Soyad = "Demir", Telefon = "0987654321", Mail = "ayse.demir@example.com" , Favori=true },
            new KisiKayit { Ad = "Mehmet", Soyad = "Kaya", Telefon = "5555555555", Mail = "mehmet.kaya@example.com" },
            new KisiKayit { Ad = "Elif", Soyad = "Çelik", Telefon = "4444444444", Mail = "elif.celik@example.com" },
            new KisiKayit { Ad = "Ali", Soyad = "Yıldız", Telefon = "3333333333", Mail = "ali.yildiz@example.com" },
            new KisiKayit { Ad = "Zeynep", Soyad = "Kara", Telefon = "2222222222", Mail = "zeynep.kara@example.com" }
        };

        // Komutlar ÖZELLİK olmalı: { get; }
        // "public ICommand EkleCommand;" gibi ALAN (field) olarak yazılırsa
        // XAML'deki {Binding EkleCommand} onu bulamaz ve düğme hiçbir şey yapmaz.
        public ICommand EkleCommand { get; }
        public ICommand SilCommand { get; }
        public ICommand DuzenleCommand { get; }
        public ICommand FavoriCommand { get; }

        public RehberViewModel()
        {
            EkleCommand = new Command(async () => await KisiEkle());
            DuzenleCommand = new Command<KisiKayit>(async kisi => await KisiDuzenle(kisi));
            SilCommand = new Command<KisiKayit>(async kisi => await KisiSil(kisi));
            // Favori: beklenecek bir iş yok, async gerekmez.
            // KisiKayit INotifyPropertyChanged olduğu için satırdaki yıldız ve menü metni kendiliğinden güncellenir.
            FavoriCommand = new Command<KisiKayit>(kisi => kisi.Favori = !kisi.Favori);
        }

        private async Task KisiEkle()
        {
            // YENİ KİŞİ: yalnızca listeyi gönderiyoruz.
            // "Kisi" anahtarı gönderilirse form sayfası bunu düzenleme sanar
            // ve kaydedilen kişi listeye eklenmez.
            var parametre = new Dictionary<string, object>
            {
                { "Liste", Kisiler }
            };
            await Shell.Current.GoToAsync(nameof(Views.KisiEklemeDuzenlemePage), parametre);
        }

        private async Task KisiDuzenle(KisiKayit kisi)
        {
            // DÜZENLEME: kişiyi ve listeyi gönderiyoruz
            var parametre = new Dictionary<string, object>
            {
                { "Kisi", kisi },
                { "Liste", Kisiler }
            };
            await Shell.Current.GoToAsync(nameof(Views.KisiEklemeDuzenlemePage), parametre);
        }


        private async Task KisiSil(KisiKayit kisi)
        {
            // silmeden önce onay al
            bool onay = await Shell.Current.DisplayAlertAsync("Kişi Sil", $"{kisi.AdSoyad} " +
                $"kişisini silmek istediğinize emin misiniz?", "Evet", "Hayır");

            if(onay)
            {
                Kisiler.Remove(kisi);
            }
        }


    }
}
