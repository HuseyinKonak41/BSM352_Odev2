using System;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace BSM352_Odev2;

public partial class RenkSeciciSayfasi : ContentPage
{
    public RenkSeciciSayfasi()
    {
        InitializeComponent(); // Sayfa bileþenlerini baþlat
        UpdateColor(); // Baþlangýçta renk gösterimini güncelle
    }

    private void OnColorChanged(object sender, ValueChangedEventArgs e)
    {
        lblRed.Text = ((int)sliderRed.Value).ToString();   // Kýrmýzý deðerini etiketle göster
        lblGreen.Text = ((int)sliderGreen.Value).ToString(); // Yeþil deðerini etiketle göster
        lblBlue.Text = ((int)sliderBlue.Value).ToString();   // Mavi deðerini etiketle göster
        UpdateColor(); // Renk kutusunu ve hex kodunu güncelle
    }

    private void UpdateColor()
    {
        int r = (int)sliderRed.Value;   // Slider’dan kýrmýzý deðeri al
        int g = (int)sliderGreen.Value; // Slider’dan yeþil deðeri al
        int b = (int)sliderBlue.Value;  // Slider’dan mavi deðeri al

        Color yeniRenk = Color.FromRgb(r, g, b); // Yeni renk oluþtur
        mainGrid.BackgroundColor = yeniRenk; // Arka planý deðiþtir
        lblHex.Text = yeniRenk.ToHex(); // Hex kodunu güncelle
    }

    private async void OnCopyClicked(object sender, EventArgs e)
    {
        string renkKodu = lblHex.Text; // Hex kodunu al
        await Clipboard.SetTextAsync(renkKodu); // Panoya kopyala
        await DisplayAlertAsync("Kopyalandý", $"{renkKodu}", "OK"); // Kullanýcýya mesaj göster
    }

    private void OnRandomClicked(object sender, EventArgs e)
    {
        Random rnd = new Random();// Rastgele sayý üretici oluþtur
        sliderRed.Value = rnd.Next(0, 256);// Kýrmýzý slider’ý rastgele ayarla
        sliderGreen.Value = rnd.Next(0, 256);// Yeþil slider’ý rastgele ayarla
        sliderBlue.Value = rnd.Next(0, 256);// Mavi slider’ý rastgele ayarla
    }
}
