namespace MauiAppCadastroEventos;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
    }

    // Forma moderna e correta de definir a página inicial sem usar a propriedade obsoleta MainPage
    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new NavigationPage(new Views.CadastroEvento()));
    }
}