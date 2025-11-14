using System;
using Microsoft.Maui.Controls;

namespace BSM352_Odev2;

public partial class KrediHesaplamaSayfasi : ContentPage
{
    public KrediHesaplamaSayfasi()
    {
        InitializeComponent(); // Sayfa bileþenlerini baþlatýr
    }

    private void OnVadeChanged(object sender, ValueChangedEventArgs e)
    {
        if (lblVade != null)
        {
            lblVade.Text = $"{Math.Round(e.NewValue)} Ay"; // Slider deðerini etikete yaz
        }
    }

    private async void OnHesaplaClicked(object sender, EventArgs e)
    {
        entryTutar.Unfocus(); // Klavyeyi kapatma
        entryFaiz.Unfocus();  // Klavyeyi kapatma

        // Boþ alan kontrolü
        if (pickerKrediTuru.SelectedIndex == -1 ||
            string.IsNullOrEmpty(entryTutar.Text) ||
            string.IsNullOrEmpty(entryFaiz.Text))
        {
            await DisplayAlertAsync("Hata", "Lütfen tür, tutar ve faiz alanlarýný doldurunuz.", "Tamam");
            return;
        }

        try
        {
            string tutarText = entryTutar.Text.Replace(".", ","); // Nokta ? virgül dönüþümü
            string faizText = entryFaiz.Text.Replace(".", ",");   // Nokta ? virgül dönüþümü

            double Tutar = Convert.ToDouble(tutarText); // Tutarý sayýya çevir
            double Oran = Convert.ToDouble(faizText);   // Faizi sayýya çevir
            double Vade = Math.Round(sliderVade.Value); // Vade deðerini al

            // Negatif veya sýfýr kontrolü
            if (Tutar <= 0 || Oran <= 0)
            {
                await DisplayAlertAsync("Uyarý", "Lütfen 0'dan büyük deðer giriniz.", "Tamam");
                return;
            }

            double KKDF = 0; // Ek vergi
            double BSMV = 0; // Ek vergi
            string secilen = pickerKrediTuru.SelectedItem?.ToString(); // Kredi türünü al

            // Kredi türüne göre vergi oranlarý
            if (secilen == "Ýhtiyaç Kredisi") { KKDF = 0.15; BSMV = 0.10; }
            else if (secilen == "Konut Kredisi") { KKDF = 0; BSMV = 0; }
            else if (secilen == "Taþýt Kredisi") { KKDF = 0.15; BSMV = 0.05; }
            else { KKDF = 0; BSMV = 0.05; }

            double brutFaiz = ((Oran + (Oran * BSMV) + (Oran * KKDF)) / 100); // Toplam faiz oraný

            double pay = Math.Pow(1 + brutFaiz, Vade) * brutFaiz; // Formülün paydayý oluþturan kýsmý
            double payda = Math.Pow(1 + brutFaiz, Vade) - 1;      // Formülün pay kýsmý

            double taksit = (pay / payda) * Tutar;     // Aylýk taksit
            double toplamOdeme = taksit * Vade;        // Toplam ödeme
            double toplamFaiz = toplamOdeme - Tutar;   // Toplam faiz

            lblAylikTaksit.Text = $"Aylýk Taksit: {taksit:N2} TL"; // Sonuç yazdýr
            lblToplamOdeme.Text = $"Toplam Ödeme: {toplamOdeme:N2} TL";
            lblToplamFaiz.Text = $"Toplam Faiz: {toplamFaiz:N2} TL";
        }
        catch (Exception)
        {
            await DisplayAlertAsync("Hata", "Lütfen sayýsal deðerleri kontrol ediniz.", "Tamam"); // Hata mesajý
        }
    }
}
