using CalculatorApi.Controllers;
using Xunit;

namespace CalculatorApi.Tests;

public class WeatherForecastTests
{
    [Fact]
    public void Get_ReturnsFiveForecasts()
    {
        var controller = new WeatherForecastController();

        var forecasts = controller.Get().ToArray();

        Assert.Equal(5, forecasts.Length);
        Assert.All(forecasts, forecast =>
        {
            Assert.InRange(forecast.TemperatureC, -20, 54);
            Assert.NotNull(forecast.Summary);
        });
    }
}
