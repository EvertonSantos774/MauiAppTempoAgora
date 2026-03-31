using MauiAppTempoAgora.Models;
using MauiAppTempoAgora.Services;
using Microsoft.Maui.Networking;

namespace MauiAppTempoAgora
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private async void Button_Clicked(object sender, EventArgs e)
        {
            try
            {
                if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
                {
                    await DisplayAlert("Erro", "Sem conexão com a internet.", "OK");
                    return;
                }

                if (!string.IsNullOrEmpty(txt_cidade.Text))
                {
                    Tempo? t = await DataService.GetPrevisao(txt_cidade.Text);

                    if(t != null) 
                    {
                        string dados_previsao = "";

                        dados_previsao = $"Latitude: {t.lat} \n" +
                                         $"Longitude: {t.lon} \n" +
                                         $"Nascer do Sol: {t.sunrise} \n" +
                                         $"Por do Sol: {t.sunset} \n" +
                                         $"Temp Máx: {t.temp_max} ºC\n" +
                                         $"Temp Min: {t.temp_min} ºC\n" +

                                        $"Clima Descr: {t.description} \n" +
                                        $"Vel Vento: {t.speed} m/s \n" +
                                        $"Visibilidade: {t.visibility / 1000} km\n";

                        lbl_res.Text = dados_previsao;

                    } else
                    {

                        await DisplayAlert("Erro", "Cidade não encontrada!", "OK");
                    }

                } else
                {
                    lbl_res.Text = "Preencha a cidade.";
                }

            } catch(Exception)
            {
                await DisplayAlert("Erro", "Erro ao conectar com a API ou sem internet.", "OK");
            }
        }
    }

}
