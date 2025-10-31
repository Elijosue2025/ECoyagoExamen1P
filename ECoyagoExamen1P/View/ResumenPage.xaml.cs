namespace ECoyagoExamen1P.View;

public partial class ResumenPage : ContentPage
{
    public ResumenPage(DatosRegistro datos)
    {
        InitializeComponent();

        // Mostrar datos
        lblUsuarioConectado.Text = $"Usuario conectado: {datos.Usuario}";
        lblNombre.Text = datos.Nombre;
        lblApellido.Text = datos.Apellido;
        lblVA.Text = $"{datos.VA} VA";
        lblFecha.Text = datos.Fecha;
        lblCiudad.Text = datos.Ciudad;
        lblMontoInicial.Text = $"${datos.MontoInicial:F2}";
        lblCuotaMensual.Text = $"${datos.CuotaMensual:F2}";
        lblPagoTotal.Text = $"${datos.PagoTotal:F2}";
    }

    private async void OnCerrarSesionClicked(object sender, EventArgs e)
    {
        bool confirmar = await DisplayAlert(
            "Cerrar Sesión",
            "¿Está seguro de que desea cerrar sesión?",
            "Sí",
            "No");

        if (confirmar)
        {
            // Volver al Login (limpiar toda la pila de navegación)
            await Navigation.PopToRootAsync();
        }
    }
}
