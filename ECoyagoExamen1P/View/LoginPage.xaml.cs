namespace ECoyagoExamen1P.View;

public partial class LoginPage : ContentPage
{
    // Matriz 3x2 de usuarios y contraseñas
    private string[,] credenciales = new string[3, 2]
    {
            { "estudiante2025", "moviles" },
            { "uisrael", "2025" },
            { "sistemas", "2025_1" }
    };

    public LoginPage()
    {
        InitializeComponent();
    }

    private async void OnIniciarSesionClicked(object sender, EventArgs e)
    {
        string usuario = txtUsuario.Text?.Trim();
        string password = txtPassword.Text?.Trim();

        if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(password))
        {
            await DisplayAlert("Error", "Por favor complete todos los campos", "OK");
            return;
        }

        // Validar credenciales usando la matriz
        bool loginExitoso = false;
        for (int i = 0; i < credenciales.GetLength(0); i++)
        {
            if (credenciales[i, 0] == usuario && credenciales[i, 1] == password)
            {
                loginExitoso = true;
                break;
            }
        }

        if (loginExitoso)
        {
            // Abrir ventana Registro
            await Navigation.PushAsync(new RegistroPage(usuario));
            txtUsuario.Text = string.Empty;
            txtPassword.Text = string.Empty;
        }
        else
        {
            await DisplayAlert("Error", " Datos incorrectos. Usuario o contraseña inválidos.", "OK");
            txtPassword.Text = string.Empty;
        }
    }

    private async void OnAcercaDeClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new AcercaDePage("Invitado"));
    }
}
