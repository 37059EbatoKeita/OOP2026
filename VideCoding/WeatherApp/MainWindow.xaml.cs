using System.Windows;
using WeatherApp.Services;

namespace WeatherApp {
    public partial class MainWindow : Window {
        private readonly WeatherService _weatherService =
            new WeatherService();

        public MainWindow() {
            InitializeComponent();

            Loaded += MainWindow_Loaded;
        }


        private string ConvertWeatherCode(int code) {
            return code switch {
                0 => "快晴",
                1 => "晴れ",
                2 => "やや曇り",
                3 => "曇り",

                61 => "小雨",
                63 => "雨",
                65 => "大雨",

                _ => $"不明 ({code})"
            };
        }

        private async void MainWindow_Loaded(
            object sender,
            RoutedEventArgs e) {
            try {
                var weather =
                    await _weatherService.GetCurrentWeatherAsync();

                TemperatureText.Text =
                    $"気温：{weather.Temperature} ℃";

                WeatherText.Text =
                    $"天気：{ConvertWeatherCode(weather.WeatherCode)}";

                HumidityText.Text =
                    $"湿度：{weather.Humidity} %";

                WindSpeedText.Text =
                    $"風速：{weather.WindSpeed} m/s";

                if (weather.Forecasts.Count > 0) {
                    var tomorrow = weather.Forecasts[0];

                    ForecastText.Text =
                        $"予報確認: {tomorrow.Date} 最高{tomorrow.MaxTemperature}℃ 最低{tomorrow.MinTemperature}℃";

                    ForecastGrid.ItemsSource =
                    weather.Forecasts;
                }
            }
            catch (Exception ex) {
                TemperatureText.Text =
                    "取得失敗";

                MessageBox.Show(
                    ex.Message,
                    "エラー");
            }
        }
    }
}