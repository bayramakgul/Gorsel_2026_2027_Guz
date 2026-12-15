using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace MauiApp_Hf13_Firebase.Models
{
    public class KisiKayit : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void NotifyPropertyChanged([System.Runtime.CompilerServices.CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        // alanlar
        private string _id, _ad, _soyad, _telefon, _mail,_resim;
        private bool _favori;

        public string Id
        {
            get
            {
                if(string.IsNullOrEmpty(_id))
                    _id = Guid.NewGuid().ToString();
                return _id;
            }
            set
            {
                if (_id != value)
                {
                    _id = value;
                    NotifyPropertyChanged();
                }
            }
        }

        // özellikler
        public string Ad
        {
            get => _ad;
            set
            {
                if (_ad != value)
                {
                    _ad = value;
                    NotifyPropertyChanged();
                    NotifyPropertyChanged(nameof(AdSoyad));
                }
            }
        }
        public string Soyad
        {
            get => _soyad; 
            set
            {
                if (_soyad != value)
                {
                    _soyad = value;
                    NotifyPropertyChanged();
                    NotifyPropertyChanged(nameof(AdSoyad));
                }
            }
        }

        // [JsonIgnore]: hesaplanan özellik, Firebase'e yazılmasın (FirebaseDatabase.net Newtonsoft.Json kullanır)
        [Newtonsoft.Json.JsonIgnore]
        public string AdSoyad => $"{Ad} {Soyad}";

        public string Telefon
        {
            get =>_telefon; 
            set
            {
                if (_telefon != value)
                {
                    _telefon = value;
                    NotifyPropertyChanged();
                }
            }
        }

        public string Mail
        {
            get => _mail; 
            set
            {
                if (_mail != value)
                {
                    _mail = value;
                    NotifyPropertyChanged();
                }
            }
        }

        public string Resim
        {
            get
            {
                if (string.IsNullOrEmpty(_resim))
                    return "user.png";
                return _resim;
            }
            set
            {
                if (_resim != value)
                {
                    _resim = value;
                    NotifyPropertyChanged();
                }
            }
        }

        public bool Favori
        {
            get => _favori;
            set
            {
                if (_favori != value)
                {
                    _favori = value;
                    NotifyPropertyChanged();
                    NotifyPropertyChanged(nameof(FavoriMetni)); // menü/kaydırma metni de değişsin
                }
            }
        }

        // Kaydırma düğmesi ve Sağ tıklama menüsü için kullanılacak metin
        // Favori alanı true ise "Favorilerden Kaldır", false ise "Favorilere Ekle" metni döndürür
        [Newtonsoft.Json.JsonIgnore]
        public string FavoriMetni => Favori ? "Favorilerden Kaldır" : "Favorilere Ekle";
    }
}
