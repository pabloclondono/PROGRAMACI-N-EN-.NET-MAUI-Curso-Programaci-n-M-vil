namespace ClimaApp;

public partial class MainPage : ContentPage
{
    private WeatherData weatherData;

    public MainPage()
    {
        InitializeComponent();

        weatherData = new WeatherData
        {
            Temperature = 24.5,
            Humidity = 65,
            Condition = "Parcialmente nublado"
        };

        BindingContext = weatherData;
    }

    private void OnActualizarClicked(object sender, EventArgs e)
    {
        var random = new Random();
        weatherData.Temperature = random.Next(15, 35) + random.NextDouble();
        weatherData.Humidity = random.Next(40, 90);

        string[] conditions = { "Soleado", "Parcialmente nublado", "Nublado", "Lluvioso" };
        weatherData.Condition = conditions[random.Next(conditions.Length)];
    }
}
