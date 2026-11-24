using System.Net.Http;
using System.Text.Json;
using WeatherApp.Models;
using System.Collections.Generic;

namespace WeatherApp.Services {
    public class WeatherService {
        private readonly HttpClient _httpClient = new HttpClient();

        public async Task<WeatherData> GetCurrentWeatherAsync() {
            string url =
                    "https://api.open-meteo.com/v1/forecast" +
                    "?latitude=35.6895" +
                    "&longitude=139.6917" +
                    "&current=temperature_2m,relative_humidity_2m,wind_speed_10m,weather_code" +
                    "&daily=weather_code,temperature_2m_max,temperature_2m_min,precipitation_probability_max" +
                    "&forecast_days=7";

            string json = await _httpClient.GetStringAsync(url);

            using JsonDocument document = JsonDocument.Parse(json);

            var current =
                document.RootElement.GetProperty("current");

            var daily =
                document.RootElement.GetProperty("daily");

            var dates =
                daily.GetProperty("time");

            var weatherCodes =
                daily.GetProperty("weather_code");

            var maxTemps =
                daily.GetProperty("temperature_2m_max");

            var minTemps =
                daily.GetProperty("temperature_2m_min");

            var precipitationProbabilities =
                daily.GetProperty("precipitation_probability_max");

            var forecasts =
                new List<DailyForecast>();

            for (int i = 0; i < dates.GetArrayLength(); i++) {
                int code = weatherCodes[i].GetInt32();

                forecasts.Add(new DailyForecast {
                    Date = dates[i].GetString(),

                    WeatherCode = code,

                    Weather = GetWeatherText(code),

                    MaxTemperature =
                        maxTemps[i].GetDouble(),

                    MinTemperature =
                        minTemps[i].GetDouble(),

                    PrecipitationProbability =
                        precipitationProbabilities[i].GetInt32()
                });
            }

            double temperature =
                current.GetProperty("temperature_2m").GetDouble();

            double humidity =
                current.GetProperty("relative_humidity_2m").GetDouble();

            double windSpeed =
                current.GetProperty("wind_speed_10m").GetDouble();

            int weatherCode =
                current.GetProperty("weather_code").GetInt32();

            return new WeatherData {
                Temperature = temperature,
                Humidity = humidity,
                WindSpeed = windSpeed,
                WeatherCode = weatherCode,
                Forecasts = forecasts
            };
        }
        private string GetWeatherText(int code) {
            return code switch {
                0 => "快晴",
                1 => "晴れ",
                2 => "やや曇り",
                3 => "曇り",

                61 => "小雨",
                63 => "雨",
                65 => "大雨",

                _ => "不明"
            };
        }
    }
}