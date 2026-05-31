using System;

namespace MauiAppCadastroEventos.Views;

public partial class EventoCadastrado : ContentPage
{
    public EventoCadastrado()
    {
        InitializeComponent();
    }

    // Adicionado o '?' no object para eliminar o aviso de nulidade do parâmetro
    private async void Button_Clicked(object? sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}