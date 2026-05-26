using System;

namespace MiTerceraAppMAUI
{
    public partial class MainPage : ContentPage
    {
        private WeatherData weatherData;

        public MainPage()
        {
            InitializeComponent();

            // Crear datos de ejemplo iniciales
            weatherData = new WeatherData
            {
                Temperature = 24.5,
                Humidity = 65,
                Condition = "⛅ Parcialmente nublado"
            };

            // Asignar el BindingContext para que el XAML pueda leer las propiedades
            this.BindingContext = weatherData;
        }

        private void OnActualizarClicked(object sender, EventArgs e)
        {
            var random = new Random();
            
            // Cambiar los valores del objeto; el Data Binding actualizará la pantalla automáticamente
            weatherData.Temperature = random.Next(15, 35) + random.NextDouble();
            weatherData.Humidity = random.Next(40, 90);
            
            string[] conditions = { "☀️ Soleado", "⛅ Parcialmente Nublado", "☁️ Nublado", "🌧️ Lluvioso" };
            weatherData.Condition = conditions[random.Next(conditions.Length)];
        }
    }
}
