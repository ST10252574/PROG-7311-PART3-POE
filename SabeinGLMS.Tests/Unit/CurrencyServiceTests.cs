using SabeinGLMS.API.Services;
using Xunit;

namespace SabeinGLMS.Tests.Unit
{
    public class CurrencyServiceTests
    {
        private static CurrencyService CreateService()
        {
            return new CurrencyService(
                new System.Net.Http.HttpClient(),
                new Microsoft.Extensions.Configuration.ConfigurationBuilder().Build());
        }

        [Fact]
        public void ConvertUsdToZar_CorrectMath_ReturnsRounded()
        {
            var service = CreateService();
            var result = service.ConvertUsdToZar(100m, 18.5m);
            Assert.Equal(1850.00m, result);
        }

        [Fact]
        public void ConvertUsdToZar_SmallAmount_CorrectPrecision()
        {
            var service = CreateService();
            var result = service.ConvertUsdToZar(1m, 18.756m);
            Assert.Equal(18.76m, result);
        }

        [Fact]
        public void ConvertUsdToZar_ZeroAmount_ReturnsZero()
        {
            var service = CreateService();
            var result = service.ConvertUsdToZar(0m, 18.5m);
            Assert.Equal(0.00m, result);
        }

        [Fact]
        public void ConvertUsdToZar_NegativeAmount_ThrowsArgumentException()
        {
            var service = CreateService();
            Assert.Throws<ArgumentException>(() => service.ConvertUsdToZar(-10m, 18.5m));
        }

        [Fact]
        public void ConvertUsdToZar_ZeroRate_ThrowsArgumentException()
        {
            var service = CreateService();
            Assert.Throws<ArgumentException>(() => service.ConvertUsdToZar(100m, 0m));
        }

        [Fact]
        public void ConvertUsdToZar_LargeAmount_CorrectResult()
        {
            var service = CreateService();
            var result = service.ConvertUsdToZar(50000m, 19.25m);
            Assert.Equal(962500.00m, result);
        }

        [Theory]
        [InlineData(100, 18.00, 1800.00)]
        [InlineData(250, 17.50, 4375.00)]
        [InlineData(0.01, 20.00, 0.20)]
        public void ConvertUsdToZar_MultipleInputs_CorrectResults(decimal usd, decimal rate, decimal expected)
        {
            var service = CreateService();
            var result = service.ConvertUsdToZar(usd, rate);
            Assert.Equal(expected, result);
        }
    }
}
