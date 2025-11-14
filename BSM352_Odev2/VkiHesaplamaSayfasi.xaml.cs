using System;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace BSM352_Odev2;

public partial class VkiHesaplamaSayfasi : ContentPage
{
    public VkiHesaplamaSayfasi()
    {
        InitializeComponent(); // Sayfa bileþenlerini baþlat
        HesaplaVeGuncelle(); // Baþlangýçta VKÝ deðerini hesapla ve güncelle
    }

    private void OnDegerlerDegisti(object sender, ValueChangedEventArgs e)
    {
        HesaplaVeGuncelle(); // Slider deðiþtiðinde VKÝ'yi tekrar hesapla
    }

    private void HesaplaVeGuncelle()
    {
        double kilo = Math.Round(sliderKilo.Value); // Slider’dan kilo deðerini al ve yuvarla
        double boyCm = Math.Round(sliderBoy.Value); // Slider’dan boy deðerini al ve yuvarla

        lblKilo.Text = $"{kilo} kg"; // Kilo etiketi güncelle
        lblBoy.Text = $"{boyCm} cm";  // Boy etiketi güncelle

        double boyMetre = boyCm / 100.0; // Boyu metreye çevir
        double vki = kilo / (boyMetre * boyMetre); // VKÝ hesaplama formülü

        lblSonuc.Text = vki.ToString("N2"); // Sonucu iki ondalýk ile yaz

        string durum = ""; // VKÝ durumu metni
        Color durumRengi = Colors.Gray; // Varsayýlan renk

        // VKÝ aralýklarýna göre durum ve renk belirle
        if (vki < 16)
        {
            durum = "Ýleri Düzeyde Zayýf";
            durumRengi = Colors.Red;
        }
        else if (vki < 17)
        {
            durum = "Orta Düzeyde Zayýf";
            durumRengi = Colors.OrangeRed;
        }
        else if (vki < 18.5)
        {
            durum = "Hafif Düzeyde Zayýf";
            durumRengi = Colors.Orange;
        }
        else if (vki < 25)
        {
            durum = "Normal Kilolu";
            durumRengi = Colors.SeaGreen;
        }
        else if (vki < 30)
        {
            durum = "Hafif Þiþman / Fazla Kilolu";
            durumRengi = Colors.Orange;
        }
        else if (vki < 35)
        {
            durum = "1. Derecede Obez";
            durumRengi = Colors.OrangeRed;
        }
        else if (vki < 40)
        {
            durum = "2. Derecede Obez";
            durumRengi = Colors.Red;
        }
        else
        {
            durum = "3. Derecede Obez / Morbid Obez";
            durumRengi = Colors.DarkRed;
        }

        lblDurum.Text = durum; // Durum etiketini güncelle

        if (borderSonuc != null)
        {
            borderSonuc.BackgroundColor = durumRengi; // Sonuç kutusunun rengini deðiþtir
        }
    }
}
