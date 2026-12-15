using Firebase.Auth;
using Firebase.Auth.Providers;
using Firebase.Database;
using Firebase.Database.Query;

using MauiApp_Hf13_Firebase.Models;

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Text;

namespace MauiApp_Hf13_Firebase.Services
{

    public class FirebaseServisi
    {
        // firebase servis ayarları
        public const string _ApiKey = "AIzaSyBeB-34ypqHhbwBciPLXlROUxQfcFL1TB8";
        public const string _AuthDomain ="contacts2026-6e0b0.firebaseapp.com";
        public const string _DatabaseUrl = "https://contacts2026-6e0b0-default-rtdb.firebaseio.com";

        // oturum açma/kapatma
        private static FirebaseAuthClient _client = new FirebaseAuthClient(new FirebaseAuthConfig
        {
            ApiKey = _ApiKey,
            AuthDomain = _AuthDomain,
            Providers = new FirebaseAuthProvider[]{ new EmailProvider() },
        });

        public static bool OturumAcik => _client.User != null;

        public static string UserMail => _client.User?.Info?.Email ?? "";

        public static string Uid => _client.User.Uid;

        public static async Task GirisYap(string mail, string pass)
        {
            await _client.SignInWithEmailAndPasswordAsync(mail, pass);
        }

        public static async Task Kaydol(string mail, string pass)
        {
            await _client.CreateUserWithEmailAndPasswordAsync(mail, pass);
        }

        public static void OturumKapat()
        {
            _client.SignOut();
        }


        // veritabanı bağlantısı
        public static FirebaseClient _dbClient = new FirebaseClient(
            _DatabaseUrl ,
            new FirebaseOptions
            {
                AuthTokenAsyncFactory=()=>_client.User!.GetIdTokenAsync()
            });


        public static async Task<List<KisiKayit>> KisileriYukle()
        {
            // OnceAsync: düğümün altındaki kayıtları bir kez okur.
            // Her kayıt için Key = düğüm adı (kişinin Id'si), Object = KisiKayit
            IReadOnlyCollection<FirebaseObject<KisiKayit>> kayitlar = 
                await _dbClient.Child("rehber")
                .Child(Uid) .OnceAsync<KisiKayit>();

            List<KisiKayit> kisiler = new List<KisiKayit>();
            foreach (FirebaseObject<KisiKayit> kayit in kayitlar)
            {
                KisiKayit kisi = kayit.Object;
                kisi.Id = kayit.Key;

                // Resim, fotoğrafın bu cihazdaki dosya yoludur. Kişi başka bir cihazda eklendiyse
                // dosya burada yoktur; o zaman varsayılan resmi (user.png) gösteriyoruz.
                if (kisi.Resim != "user.png" && !File.Exists(kisi.Resim))
                    kisi.Resim = "";

                kisiler.Add(kisi);
            }

            // Ada göre sırala (Türkçe harf sırasıyla: Ç, Ğ, İ, Ö, Ş, Ü doğru yerde olsun)
            return kisiler.OrderBy(k => k.AdSoyad, StringComparer.Create(new CultureInfo("tr-TR"), true)).ToList();
        }

        public static async Task KisiKaydet(KisiKayit kisi)
        {
            await _dbClient.Child("rehber")
                .Child(Uid) // her kişinin rahberi farklı olsun diye kullanıcı id'si ile alt düğüm açıyoruz
                .Child(kisi.Id)
                .PutAsync(kisi);
        }

        public static async Task KisiSil(KisiKayit kisi)
        {
            await _dbClient.Child("rehber")
                .Child(Uid) // her kişinin rahberi farklı olsun diye kullanıcı id'si ile alt düğüm açıyoruz
                .Child(kisi.Id)
                .DeleteAsync();
        }

        // Firebase'den gelen hataları kullanıcının anlayacağı Türkçe mesaja çevirir.
        public static string HataMesaji(Exception ex)
        {
            if (ex is FirebaseAuthHttpException oturumHatasi)
            {
                // Sunucudan hiç yanıt gelmediyse sorun bağlantıdadır
                if (string.IsNullOrEmpty(oturumHatasi.ResponseData))
                    return "Firebase'e bağlanılamadı. İnternet bağlantınızı kontrol edin.";

                // Yeni Firebase projeleri yanlış e-posta/parolada INVALID_LOGIN_CREDENTIALS döndürür.
                // Paket bu kodu tanımadığı için yanıtın içine bakıyoruz.
                if (oturumHatasi.ResponseData.Contains("INVALID_LOGIN_CREDENTIALS"))
                    return "E-posta veya parola hatalı.";

                switch (oturumHatasi.Reason)
                {
                    case AuthErrorReason.WrongPassword:
                    case AuthErrorReason.UnknownEmailAddress:
                    case AuthErrorReason.UserNotFound:
                        return "E-posta veya parola hatalı.";
                    case AuthErrorReason.InvalidEmailAddress:
                        return "Geçerli bir e-posta adresi girin.";
                    case AuthErrorReason.WeakPassword:
                        return "Parola en az 6 karakter olmalı.";
                    case AuthErrorReason.EmailExists:
                        return "Bu e-posta ile açılmış bir hesap zaten var. Oturum açmayı deneyin.";
                    case AuthErrorReason.TooManyAttemptsTryLater:
                        return "Çok fazla deneme yapıldı. Biraz sonra tekrar deneyin.";
                    case AuthErrorReason.UserDisabled:
                        return "Bu hesap devre dışı bırakılmış.";
                    case AuthErrorReason.OperationNotAllowed:
                        return "Firebase konsolunda E-posta/Parola ile giriş etkinleştirilmemiş.";
                    case AuthErrorReason.InvalidApiKey:
                        return "API anahtarı geçersiz.";
                    default:
                        return "Oturum açılamadı (" + oturumHatasi.Reason + ").";
                }
            }

            if (ex is FirebaseException veritabaniHatasi)
            {
                // Oturum jetonu yenilenemediyse asıl hata içeridedir
                if (veritabaniHatasi.InnerException is FirebaseAuthHttpException)
                    return HataMesaji(veritabaniHatasi.InnerException);
                if (veritabaniHatasi.StatusCode == HttpStatusCode.Unauthorized)
                    return "Veritabanına erişim izni yok. Firebase güvenlik kurallarını kontrol edin.";
                if (veritabaniHatasi.StatusCode == HttpStatusCode.NotFound)
                    return "Veritabanı bulunamadı. FirebaseServisi.cs içindeki _DatabaseUrl adresini kontrol edin.";
                if (veritabaniHatasi.InnerException is HttpRequestException)
                    return "Firebase'e bağlanılamadı. İnternet bağlantınızı ve veritabanı adresini kontrol edin.";
                return "Veritabanı hatası (" + (int)veritabaniHatasi.StatusCode + ").";
            }

            if (ex is HttpRequestException)
                return "Firebase'e bağlanılamadı. İnternet bağlantınızı kontrol edin.";

            // FirebaseAuthentication.net, AuthDomain hatalıysa bu İngilizce mesajı verir
            if (ex.Message.Contains("Auth domain"))
                return "AuthDomain hatalı. FirebaseServisi.cs içindeki _AuthDomain <proje-kimliği>.firebaseapp.com olmalı.";

            // Diğer hatalar
            return ex.Message;
        }

    }


}
