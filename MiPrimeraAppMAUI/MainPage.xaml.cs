namespace MiPrimeraAppMAUI;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private void OnSaludarClicked(object sender, EventArgs e)
    {
        // Validación obligatoria de la rúbrica (Manejo de errores)
        if (!string.IsNullOrWhiteSpace(nombreEntry.Text))
        {
            mensajeLabel.Text = $"¡Hola, {nombreEntry.Text}!";
            mensajeLabel.TextColor = Colors.DarkGreen;
        }
        else
        {
            mensajeLabel.Text = "Por favor ingresa tu nombre";
            mensajeLabel.TextColor = Colors.Red;
        }
    }
}