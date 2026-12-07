using MauiApp_Hf10_Rehber.Model;

namespace MauiApp_Hf10_Rehber.View
{
    public partial class KisiDuzenlemePage : ContentPage
    {
        public Action<KisiKayit> OnKisiAdded { get; set; }
        public Action<KisiKayit> OnKisiEdited { get; set; }

        bool EditMode = false;
        string kisiID = null;

        public KisiDuzenlemePage(KisiKayit kisi=null)
        {
            InitializeComponent();
            Kisi = kisi;

            if(Kisi != null)
            {
                AdEntry.Text = Kisi.Ad;
                SoyadEntry.Text = Kisi.Soyad;
                TelefonEntry.Text = Kisi.Telefon;
                EmailEntry.Text = Kisi.Email;
                if (!string.IsNullOrEmpty(Kisi.Resim))
                {
                    ImgKisi.Source = ImageSource.FromFile(Kisi.Resim);
                }
                kisiID = Kisi.Id;
                EditMode = true;
            }
        }

        public KisiKayit Kisi { get; set; } 

        private void Cancel_Clicked(object sender, EventArgs e)
        {
            Navigation.PopModalAsync();
        }

        private void Ok_Clicked(object sender, EventArgs e)
        {
            Kisi = new KisiKayit
            {
                Ad = AdEntry.Text,
                Soyad = SoyadEntry.Text,
                Telefon = TelefonEntry.Text,
                Email = EmailEntry.Text,
                Resim = ImgKisi.Source is FileImageSource fileImageSource ? fileImageSource.File : null
            };

            if (EditMode)
            {
                Kisi.Id = kisiID;
                OnKisiEdited?.Invoke(Kisi);
            }
            else
            {
                OnKisiAdded?.Invoke(Kisi);
            }
            Navigation.PopModalAsync();
        }



        private async void CameraButton_Clicked(object sender, EventArgs e)
        {
            try
            {
                // Kamerası olmayan cihazda (ör. emülatör ayarı, masaüstü) çekim yapılamaz
                if (!MediaPicker.Default.IsCaptureSupported)
                {
                    await DisplayAlertAsync("Kamera", "Bu cihazda kamera kullanılamıyor.", "Tamam");
                    return;
                }

                var image = await MediaPicker.Default.CapturePhotoAsync();

                // Kullanıcı çekimden vazgeçerse sonuç null gelir
                if (image == null)
                    return;

                ImgKisi.Source = ImageSource.FromFile(image.FullPath);
            }
            catch (PermissionException)
            {
                await DisplayAlertAsync("İzin gerekli", "Fotoğraf çekmek için kamera izni vermelisiniz.", "Tamam");
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Hata", $"Fotoğraf çekilemedi: {ex.Message}", "Tamam");
            }
        }

        private void TrashButton_Clicked(object sender, EventArgs e)
        {
            ImgKisi.Source = "user.png";
        }

        private async void GalleryButton_Clicked(object sender, EventArgs e)
        {
            try
            {
                // .NET 10: PickPhotoAsync kullanımdan kalktı, yerine PickPhotosAsync (tek seçim için SelectionLimit = 1)
                var secilenler = await MediaPicker.Default.PickPhotosAsync(new MediaPickerOptions { SelectionLimit = 1 });

                // Kullanıcı seçim yapmadan çıkarsa liste boş gelir
                var image = secilenler?.FirstOrDefault();
                if (image == null)
                    return;

                ImgKisi.Source = ImageSource.FromFile(image.FullPath);
            }
            catch (PermissionException)
            {
                await DisplayAlertAsync("İzin gerekli", "Fotoğraf seçmek için galeri izni vermelisiniz.", "Tamam");
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Hata", $"Fotoğraf seçilemedi: {ex.Message}", "Tamam");
            }
        }
    }
}
