using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace MauiApp_Hf10_Rehber.Model
{
    public class KisiKayit : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void NotifyPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private string _id, _ad, _soyad, _telefon, _email,_resim;

        public string Id { 
            get { if (_id == null)
                    _id = Guid.NewGuid().ToString();
                return _id; }
            set { _id = value;
                NotifyPropertyChanged();
            }
        }


        public string Ad 
        { 
            get => _ad;
            set
            {
                _ad = value;
                NotifyPropertyChanged();
                NotifyPropertyChanged(nameof(AdSoyad));
            }
        }
        public string Soyad { 
            get => _soyad;
            set
            {
                _soyad = value;
                NotifyPropertyChanged();
                NotifyPropertyChanged(nameof(AdSoyad));
            }
        }

        public string Telefon { 
            get => _telefon;
            set
            {
                _telefon = value;
                NotifyPropertyChanged();
            }
         }

        public string Email
        {
            get => _email;
            set
            {
                _email = value;
                NotifyPropertyChanged();
            }
        }

        public string Resim { 
            get => _resim ?? "user.png";
            set
            {
                _resim = value;
                NotifyPropertyChanged();
            }
        }

        public string AdSoyad
        {
            get { return $"{Ad} {Soyad}".Trim(); }
        }



    }
}
