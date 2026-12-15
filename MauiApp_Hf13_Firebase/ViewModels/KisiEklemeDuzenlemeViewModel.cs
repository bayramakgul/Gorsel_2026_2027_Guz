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
    public class KisiEklemeDuzenlemeViewModel : INotifyPropertyChanged , IQueryAttributable
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void NotifyPropertyChanged([System.Runtime.CompilerServices.CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        // Komutlar ÖZELLİK olmalı ({ get; }); alan olursa XAML bağlaması onları göremez.
        public ICommand KaydetCommand { get; }
        public ICommand IptalCommand { get; }

        public ICommand ResimCommand { get; }
        public ICommand ResimSilCommand { get; }

        private string _baslik = "Yeni Kişi";
        private bool _kaydediliyor; // Firebase'e yazılırken true


        private ObservableCollection<KisiKayit>? _liste; // rehber sayfasındaki liste (yeni kişi buraya eklenir)
        private KisiKayit? _orijinal; // düzenlenen kişinin listedeki asıl kaydı (yeni kişide null)
        private KisiKayit _kisi = new KisiKayit(); // formda düzenlenen kayıt (düzenlemede orijinalin KOPYASI)

        public KisiKayit Kisi
        {
            get => _kisi;
            set
            {
                if (_kisi != value)
                {
                    _kisi = value;
                    NotifyPropertyChanged();
                }
            }
        }

        public string Baslik
        {
            get => _baslik;
            set
            {
                if (_baslik != value)
                {
                    _baslik = value;
                    NotifyPropertyChanged();
                }
            }
        }

        public KisiEklemeDuzenlemeViewModel()
        {
            KaydetCommand = new Command(async () => await Kaydet());
            IptalCommand = new Command(async () => await Shell.Current.GoToAsync("..")); // kopya atılır, orijinal değişmez
            ResimCommand = new Command(async () => await ResimSec());
            ResimSilCommand = new Command(async () => await ResimSil());
        }

        private async Task Kaydet()
        {
            // Ad ve Soyad alanlarının boş olup olmadığını kontrol et
            if (string.IsNullOrWhiteSpace(Kisi.Ad) || string.IsNullOrWhiteSpace(Kisi.Soyad))
            {
                await Shell.Current.DisplayAlertAsync("Hata", "Ad ve Soyad alanları boş olamaz.", "Tamam");
                return;
            }

            // telefon ve mail alanlarının boş olup olmadığını kontrol et
            if (string.IsNullOrWhiteSpace(Kisi.Telefon) || string.IsNullOrWhiteSpace(Kisi.Mail))
            {
                await Shell.Current.DisplayAlertAsync("Hata", "Telefon ve Mail alanları boş olamaz.", "Tamam");
                return;
            }

            // mailde @ olmak zorunda
            if(!Kisi.Mail.Contains("@"))
            {
                await Shell.Current.DisplayAlertAsync("Hata", "Mail alanı geçerli bir mail adresi olmalıdır.", "Tamam");
                return;
            }

            if (_kaydediliyor) // bir kere tıkladın, sonuç gelene kadar bekle, tekrar tıklama
                return;
            _kaydediliyor = true;

            try
            {
                // Önce Firebase'e yaz. Düzenlemede Kisi'nin Id'si orijinalle aynıdır,
                // yani aynı kaydın üzerine yazılır; yeni kişide yeni bir kayıt oluşur.
                await FirebaseServisi.KisiKaydet(Kisi);
            }
            catch (Exception ex)
            {
                // Kaydedilemediyse formda kalıyoruz, kullanıcı yeniden deneyebilir
                await Shell.Current.DisplayAlertAsync("Kaydedilemedi", FirebaseServisi.HataMesaji(ex), "Tamam");
                _kaydediliyor = false;
                return;
            }

            if (_orijinal != null)
            {
                // DÜZENLEME: orijinal kaydı güncelle
                // (KisiKayit INotifyPropertyChanged olduğu için listedeki satır kendiliğinden yenilenir)
                _orijinal.Ad = Kisi.Ad;
                _orijinal.Soyad = Kisi.Soyad;
                _orijinal.Telefon = Kisi.Telefon;
                _orijinal.Mail = Kisi.Mail;
                _orijinal.Resim = Kisi.Resim;
                _orijinal.Favori = Kisi.Favori;
            }
            else
            {
                // YENİ KAYIT: listeye ekle
                _liste?.Add(Kisi);
            }

            await Shell.Current.GoToAsync(".."); // geri dön
        }

        private async Task ResimSec()
        {
            string? secim = await Shell.Current.DisplayActionSheetAsync("Resim seç",
                "Vazgeç", null, "Kamera", "Galeri");

            try
            {
                FileResult? dosya = null;

                if (secim == "Kamera")
                {
                    if (!MediaPicker.Default.IsCaptureSupported)
                    {
                        await Shell.Current.DisplayAlertAsync("Kamera yok", "Bu cihazda kamera kullanılamıyor.", "Tamam");
                        return;
                    }
                    dosya = await MediaPicker.Default.CapturePhotoAsync();
                }
                else if (secim == "Galeri")
                {
                    List<FileResult> secilenler = await MediaPicker.Default.PickPhotosAsync(new MediaPickerOptions { SelectionLimit = 1 });
                    dosya = secilenler.FirstOrDefault();
                }

                if (dosya == null)
                    return;   // vazgeçildi

                // Seçilen dosya geçici olabilir; uygulamanın kendi klasörüne kopyalıyoruz.
                string hedefYol = Path.Combine(FileSystem.AppDataDirectory, Guid.NewGuid() + Path.GetExtension(dosya.FileName));
                using (Stream kaynak = await dosya.OpenReadAsync())
                using (FileStream hedef = File.Create(hedefYol))
                {
                    await kaynak.CopyToAsync(hedef);
                }

                Kisi.Resim = hedefYol;
            }
            catch (Exception ex)
            {
                // Örn. kamera/galeri izni verilmediğinde
                await Shell.Current.DisplayAlertAsync("Resim alınamadı", ex.Message, "Tamam");
            }
        }


        private async Task ResimSil()
        {
            bool onay = await Shell.Current.DisplayAlertAsync("Resim Sil",
                "Resmi silmek istediğinize emin misiniz?", "Evet", "Hayır");
            if (onay)
            {
                Kisi.Resim = ""; // boş resim → model "user.png" döndürür
            }
        }

        // Shell, GoToAsync ile gönderilen parametreleri buraya verir.
        //   Yeni kişi : { "Liste" }
        //   Düzenleme : { "Liste", "Kisi" }
        public void ApplyQueryAttributes(IDictionary<string, object> kayitlar)
        {
            if (kayitlar.TryGetValue("Liste", out object? liste))
                _liste = liste as ObservableCollection<KisiKayit>;

            if (kayitlar.TryGetValue("Kisi", out object? deger) && deger is KisiKayit kisi)
            {
                // DÜZENLEME: orijinali sakla, forma kopyasını ver
                _orijinal = kisi;
                Kisi = new KisiKayit
                {
                    Id = kisi.Id,
                    Ad = kisi.Ad,
                    Soyad = kisi.Soyad,
                    Telefon = kisi.Telefon,
                    Mail = kisi.Mail,
                    Resim = kisi.Resim,
                    Favori = kisi.Favori
                };
                Baslik = "Kişiyi Düzenle";
            }
            else
            {
                _orijinal = null;
                Kisi = new KisiKayit();
                Baslik = "Yeni Kişi";
            }
        }
    }
}
