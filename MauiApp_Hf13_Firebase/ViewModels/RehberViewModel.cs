using MauiApp_Hf13_Firebase.Models;
using MauiApp_Hf13_Firebase.Services;

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text;
using System.Windows.Input;

namespace MauiApp_Hf13_Firebase.ViewModels
{
    public class RehberViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void NotifyPropertyChanged([System.Runtime.CompilerServices.CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        // Liste boş başlar; kişiler Yukle ile Firebase'den gelir
        public ObservableCollection<KisiKayit> Kisiler { get; set; } = new();

        private bool _yukleniyor;
        public bool Yukleniyor
        {
            get => _yukleniyor;
            set
            {
                if (_yukleniyor != value)
                {
                    _yukleniyor = value;
                    NotifyPropertyChanged();
                }
            }
        }

        // Oturum açan kullanıcının e-postası (sayfanın üstünde gösterilir)
        public string UserMail => FirebaseServisi.UserMail;

        // Komutlar ÖZELLİK olmalı: { get; }
        public ICommand EkleCommand { get; }
        public ICommand SilCommand { get; }
        public ICommand DuzenleCommand { get; }
        public ICommand FavoriCommand { get; }
        public ICommand YukleCommand { get; }
        public ICommand CikisCommand { get; }

        public RehberViewModel()
        {
            EkleCommand = new Command(async () => await KisiEkle());
            DuzenleCommand = new Command<KisiKayit>(async kisi => await KisiDuzenle(kisi));
            SilCommand = new Command<KisiKayit>(async kisi => await KisiSil(kisi));
            FavoriCommand = new Command<KisiKayit>(async kisi => await FavoriDegistir(kisi));
            YukleCommand = new Command(async () => await Yukle());
            CikisCommand = new Command(async () => await CikisYap());
        }

        // Sayfa her göründüğünde (RehberPage.OnAppearing) çağrılır
        private async Task Yukle()
        {
            if (Yukleniyor)
                return;   // aynı anda iki yükleme olmasın

            Yukleniyor = true;
            NotifyPropertyChanged(nameof(UserMail));
            try
            {
                List<KisiKayit> kisiler = await FirebaseServisi.KisileriYukle();

                Kisiler.Clear();
                foreach (KisiKayit kisi in kisiler)
                    Kisiler.Add(kisi);
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Kişiler okunamadı", FirebaseServisi.HataMesaji(ex), "Tamam");
            }
            finally
            {
                Yukleniyor = false;
            }
        }

        private async Task KisiEkle()
        {
            // YENİ KİŞİ: yalnızca listeyi gönderiyoruz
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

            if (onay)
            {
                try
                {
                    await FirebaseServisi.KisiSil(kisi);   // önce veritabanından
                    Kisiler.Remove(kisi);                  // sonra ekrandaki listeden
                }
                catch (Exception ex)
                {
                    await Shell.Current.DisplayAlertAsync("Silinemedi", FirebaseServisi.HataMesaji(ex), "Tamam");
                }
            }
        }

        private async Task FavoriDegistir(KisiKayit kisi)
        {
            kisi.Favori = !kisi.Favori;   // ekranda hemen değişsin
            try
            {
                await FirebaseServisi.KisiKaydet(kisi);
            }
            catch (Exception ex)
            {
                kisi.Favori = !kisi.Favori;   // kaydedilemediyse geri al
                await Shell.Current.DisplayAlertAsync("Kaydedilemedi", FirebaseServisi.HataMesaji(ex), "Tamam");
            }
        }

        private async Task CikisYap()
        {
            bool onay = await Shell.Current.DisplayAlertAsync("Çıkış", "Oturumu kapatmak istiyor musunuz?", "Evet", "Hayır");
            if (!onay)
                return;

            FirebaseServisi.OturumKapat();
            Kisiler.Clear();   // başka kullanıcı girerse önceki kişiler görünmesin
            await Shell.Current.GoToAsync("//MainPage"); // AppShell'deki giriş sayfasının rotası
        }
    }
}
