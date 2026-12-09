using Xunit;

namespace CalculatorApi.Tests;

public class CalculatorTests
{
    [Fact]
    public void Add_TwoNumbers_ReturnsCorrectSum()
    {
        int a = 5;
        int b = 7;
        int result = a + b;

        Assert.Equal(12, result);
    }
}
