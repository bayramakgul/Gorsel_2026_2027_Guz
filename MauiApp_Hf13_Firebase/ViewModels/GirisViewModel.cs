using MauiApp_Hf13_Firebase.Services;

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Windows.Input;

namespace MauiApp_Hf13_Firebase.ViewModels
{
    public class GirisViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void NotifyPropertyChanged([System.Runtime.CompilerServices.CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private string _mail = "", _parola = "";
        private bool _mesgul = false;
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

        public string Parola
        {
            get => _parola;
            set
            {
                if (_parola != value)
                {
                    _parola = value;
                    NotifyPropertyChanged();
                }
            }
        }

        public bool Mesgul
        {
            get => _mesgul;
            set
            {
                if (_mesgul != value)
                {
                    _mesgul = value;
                    NotifyPropertyChanged();
                }
            }
        }
    
    
        public ICommand KayitCommand { get; }
        public ICommand GirisCommand { get; }

        public GirisViewModel()
        {
            KayitCommand = new Command(async () => await Kayit());
            GirisCommand = new Command(async () => await Giris());
        }

        private async Task Kayit()
        {
            if(Mesgul) // bir kere tıkladın, sonuç gelene kadar bekle, tekrar tıklama
                return;


            if (string.IsNullOrWhiteSpace(Mail) || !Mail.Contains("@"))
            {
                await Shell.Current.DisplayAlertAsync("Eksik Bilgi",
                    "Lütfen geçerli bir e-posta adresi giriniz.", "Tamam");
                return;
            }

            if (string.IsNullOrWhiteSpace(Parola))
            {
                await Shell.Current.DisplayAlertAsync("Eksik Bilgi",
                    "Lütfen parola giriniz.", "Tamam");
                return;
            }

            if(Parola.Length < 6)
            {
                await Shell.Current.DisplayAlertAsync("Eksik Bilgi",
                    "Parola en az 6 karakter olmalıdır.", "Tamam");
                return;
            }

            // parolanın içinde en az bir rakam,
            // bir büyük harf ve
            // bir küçük harf ve
            // bir özel karakter olmalı
            int digit =0, upper = 0, lower = 0, ozel=0;
            for (int i = 0; i < Parola.Length; i++)
            {
                char c = Parola[i];
                // özel karakter: noktalama (! . @ # % * _ -) ya da sembol (+ $ = < > ^ | ~)
                if (char.IsPunctuation(c) || char.IsSymbol(c))
                    ozel++;

                if (char.IsLetterOrDigit(c))
                {
                    if (char.IsDigit(c))
                        digit++;
                    if (char.IsUpper(c))
                        upper++;
                    if (char.IsLower(c))
                        lower++;
                }
            }

            if(ozel * digit * upper * lower == 0)
            {
                await Shell.Current.DisplayAlertAsync("Eksik Bilgi",
                    "Parola en az bir rakam, bir büyük harf, bir küçük harf ve bir özel karakter içermelidir.",
                    "Tamam");
                return;
            }

            Mesgul = true;
            try
            {
                await FirebaseServisi.Kaydol(Mail, Parola);
                await Shell.Current.DisplayAlertAsync("Kayıt", "Hesabınız oluşturuldu", "Tamam");
                Parola = ""; // çıkış yapıp bu sayfaya dönülünce parola kutusu boş olsun
                await Shell.Current.GoToAsync("//RehberPage");
                    
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Hata",
                    FirebaseServisi.HataMesaji(ex), "Tamam");
            }
            finally
            {
                Mesgul = false;
            }


        }

        private async Task Giris()
        {
            if (Mesgul) // bir kere tıkladın, sonuç gelene kadar bekle, tekrar tıklama
                return;

            if (string.IsNullOrWhiteSpace(Mail) || string.IsNullOrWhiteSpace(Parola))
            {
                await Shell.Current.DisplayAlertAsync("Eksik Bilgi",
                    "Lütfen e-posta ve parola giriniz.", "Tamam");
                return;
            }

            Mesgul = true;
            try
            {
                await FirebaseServisi.GirisYap(Mail, Parola);
                Parola = ""; // çıkış yapıp bu sayfaya dönülünce parola kutusu boş olsun
                await Shell.Current.GoToAsync("//RehberPage");
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Hata",
                    FirebaseServisi.HataMesaji(ex), "Tamam");
            }
            finally
            {
                Mesgul = false;
            }

        }
    }
}
