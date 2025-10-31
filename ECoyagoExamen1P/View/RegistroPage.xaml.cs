namespace ECoyagoExamen1P.View;

public partial class RegistroPage : ContentPage
{
    private string usuarioConectado;
    private const double COSTO_UPS = 300.0;
    private const double PORCENTAJE_INICIAL = 0.15; // 15%
    private const double PORCENTAJE_INTERES = 0.05; // 5%
    private const int NUMERO_CUOTAS = 3;

    private double montoInicial;
    private double cuotaMensual;
    private double pagoTotal;

    public RegistroPage(string usuario)
    {
        InitializeComponent();
        usuarioConectado = usuario;
        lblUsuarioConectado.Text = $"Usuario conectado: {usuario}";
        dateFecha.Date = DateTime.Now;
    }

    private async void OnCalcularClicked(object sender, EventArgs e)
    {
        // Validaciones
        if (string.IsNullOrWhiteSpace(txtNombre.Text))
        {
            await DisplayAlert("Error", "Ingrese el nombre", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(txtApellido.Text))
        {
            await DisplayAlert("Error", "Ingrese el apellido", "OK");
            return;
        }

        if (pickerVA.SelectedIndex == -1)
        {
            await DisplayAlert("Error", "Seleccione el voltiamperio", "OK");
            return;
        }

        if (pickerCiudad.SelectedIndex == -1)
        {
            await DisplayAlert("Error", "Seleccione la ciudad", "OK");
            return;
        }

        // Cálculos
        // Monto inicial = 15% del costo
        montoInicial = COSTO_UPS * PORCENTAJE_INICIAL;

        // Saldo restante
        double saldoRestante = COSTO_UPS - montoInicial;

        // Cuota base (sin interés)
        double cuotaBase = saldoRestante / NUMERO_CUOTAS;

        // Cuota mensual = cuota base + 5% del costo
        cuotaMensual = cuotaBase + (COSTO_UPS * PORCENTAJE_INTERES);

        // Pago total = monto inicial + (cuota mensual * 3)
        pagoTotal = montoInicial + (cuotaMensual * NUMERO_CUOTAS);

        // Mostrar resultados
        txtMontoInicial.Text = $"${montoInicial:F2}";
        txtCuotaMensual.Text = $"${cuotaMensual:F2}";

        await DisplayAlert("Cálculo Exitoso",
            $"Monto Inicial: ${montoInicial:F2}\n" +
            $"Cuota Mensual: ${cuotaMensual:F2}\n" +
            $"Pago Total: ${pagoTotal:F2}", "OK");
    }

    private async void OnVerResumenClicked(object sender, EventArgs e)
    {
        // Validar que se haya calculado
        if (string.IsNullOrEmpty(txtMontoInicial.Text) || txtMontoInicial.Text == "Calculado automáticamente")
        {
            await DisplayAlert("Error", "Primero debe calcular los valores", "OK");
            return;
        }

        // Crear objeto con los datos
        var datos = new DatosRegistro
        {
            Usuario = usuarioConectado,
            Nombre = txtNombre.Text,
            Apellido = txtApellido.Text,
            VA = pickerVA.Items[pickerVA.SelectedIndex],
            Fecha = dateFecha.Date.ToString("dd/MM/yyyy"),
            Ciudad = pickerCiudad.Items[pickerCiudad.SelectedIndex],
            MontoInicial = montoInicial,
            CuotaMensual = cuotaMensual,
            PagoTotal = pagoTotal
        };

        await Navigation.PushAsync(new ResumenPage(datos));
    }
}

// Clase para transferir datos
public class DatosRegistro
{
    public string Usuario { get; set; }
    public string Nombre { get; set; }
    public string Apellido { get; set; }
    public string VA { get; set; }
    public string Fecha { get; set; }
    public string Ciudad { get; set; }
    public double MontoInicial { get; set; }
    public double CuotaMensual { get; set; }
    public double PagoTotal { get; set; }
}