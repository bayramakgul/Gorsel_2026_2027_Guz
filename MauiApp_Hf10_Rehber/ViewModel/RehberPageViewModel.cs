using MauiApp_Hf10_Rehber.Model;

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace MauiApp_Hf10_Rehber.ViewModel
{
    public class RehberPageViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void NotifyPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    
        public ObservableCollection<KisiKayit> Kisiler { get; set; }
        public RehberPageViewModel()
        {
            Kisiler = new()
            {
                new KisiKayit { Ad = "Ahmet", Soyad = "Yılmaz", Telefon = "1234567890", Email = "ahmet@example.com" },
                new KisiKayit { Ad = "Ayşe", Soyad = "Demir", Telefon = "0987654321", Email = "ayse@mail.com" },
                new KisiKayit { Ad = "Mehmet", Soyad = "Kaya", Telefon = "5555555555", Email = "mehmet@example.com" },
            };
        }
    }
}
