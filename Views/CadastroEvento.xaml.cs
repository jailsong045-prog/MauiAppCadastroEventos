using System;
using MauiAppCadastroEventos.Models;

namespace MauiAppCadastroEventos.Views;

public partial class CadastroEvento : ContentPage
{
    public CadastroEvento()
    {
        InitializeComponent();
    }

    // Adicionado o '?' no object sender para bater com o EventHandler do MAUI moderno
    private async void Button_Clicked(object? sender, EventArgs e)
    {
        try
        {
            Evento ev = new Evento
            {
                Nome = txt_nome.Text ?? string.Empty,
                Local = txt_local.Text ?? string.Empty,
                // O operador Value resolve caso o componente retorne DateTime? na sua versão
                DataInicio = dtpck_inicio.Date,
                DataTermino = dtpck_termino.Date,
                NumeroParticipantes = string.IsNullOrEmpty(txt_participantes.Text) ? 0 : Convert.ToInt32(txt_participantes.Text),
                CustoPorParticipante = string.IsNullOrEmpty(txt_custo.Text) ? 0 : Convert.ToDecimal(txt_custo.Text)
            };

            if (ev.DuracaoDias < 0)
            {
                // Alterado de DisplayAlert para DisplayAlertAsync conforme o aviso de obsoleto
                await this.DisplayAlertAsync("Ops", "A data de término deve ser igual ou maior que a de início.", "OK");
                return;
            }

            await Navigation.PushAsync(new EventoCadastrado()
            {
                BindingContext = ev
            });
        }
        catch (Exception)
        {
            // Removido o "ex" daqui já que não estava sendo usado
            await this.DisplayAlertAsync("Ops", "Por favor, preencha todos os campos corretamente.", "OK");
        }
    }
}