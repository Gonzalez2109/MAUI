using System;

namespace MiSegundaAppMAUI
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void OnCalcularClicked(object sender, EventArgs e)
        {
            try
            {
                // Validar entradas vacías
                if (string.IsNullOrWhiteSpace(numero1Entry.Text) ||
                    string.IsNullOrWhiteSpace(numero2Entry.Text))
                {
                    resultadoLabel.Text = "Ingrese ambos números";
                    resultadoLabel.TextColor = Colors.Red;
                    return;
                }

                // Validar si seleccionó operación
                if (operacionPicker.SelectedIndex == -1)
                {
                    resultadoLabel.Text = "Seleccione una operación";
                    resultadoLabel.TextColor = Colors.Red;
                    return;
                }

                double num1 = double.Parse(numero1Entry.Text);
                double num2 = double.Parse(numero2Entry.Text);
                double resultado = 0;

                switch (operacionPicker.SelectedIndex)
                {
                    case 0: 
                        resultado = num1 + num2; 
                        break;
                    case 1: 
                        resultado = num1 - num2; 
                        break;
                    case 2: 
                        resultado = num1 * num2; 
                        break;
                    case 3:
                        if (num2 == 0)
                        {
                            resultadoLabel.Text = "División entre cero";
                            resultadoLabel.TextColor = Colors.Red;
                            return;
                        }
                        resultado = num1 / num2;
                        break;
                }

                resultadoLabel.Text = $"= {resultado:F2}";
                resultadoLabel.TextColor = Colors.Green;
            }
            catch (Exception ex)
            {
                resultadoLabel.Text = $"Error: {ex.Message}";
                resultadoLabel.TextColor = Colors.Red;
            }
        }
    }
}
