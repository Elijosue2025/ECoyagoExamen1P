namespace ECoyagoExamen1P.View;

public partial class AcercaDePage : ContentPage
{
    public AcercaDePage(string usuario)
    {
        InitializeComponent();
        lblUsuarioConectado.Text = $"Usuario conectado: {usuario}";
    }

    private async void OnVolverClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
