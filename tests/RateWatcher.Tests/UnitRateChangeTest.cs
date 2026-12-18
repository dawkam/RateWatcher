using Microsoft.Extensions.Options;

namespace RateWatcher.Tests
{
    public class UnitRateChangeTest
    {
        [Fact]
        public void Apply_FirstRateChange()
        {
            var options = Options.Create(new RateWatcherOptions { ValueChangeThreshold = 0.01m });
            var rateChangeDetector = new RateChangeDetector(options);
            string code = "USD";
            decimal value = 3.9885m;
            var nbpData = new NBPData()
            {
                Code = code,
                Rates = [new NBPRate()
                {
                    Mid = value
                }]
            };

            var result = rateChangeDetector.IsRateChange(nbpData);

            Assert.True(result);
        }

        [Theory]
        [InlineData(3.5, "USD", 0.001, false)]
        [InlineData(3.6, "USD", 0.001, true)]
        [InlineData(3.501, "USD", 0.001, false)]
        [InlineData(3.501, "USD", 0.01, false)]
        [InlineData(4, "EUR", 0.001, false)]
        [InlineData(4.1, "EUR", 0.001, true)]

        public void Apply_RateChange_ReturnNewRate(decimal newRate, string code, decimal threshold, bool isChanged)
        {
            var options = Options.Create(new RateWatcherOptions { ValueChangeThreshold = threshold });
            var rateChangeDetector = InitTestData(options);
            var newNBPData = new NBPData()
            {
                Code = code,
                Rates = [new NBPRate()
                {
                    Mid = newRate
                }]
            };
            var result = rateChangeDetector.IsRateChange(newNBPData);
            Assert.Equal(isChanged, result);
        }


        private RateChangeDetector InitTestData(IOptions<RateWatcherOptions> options)
        {
            decimal initValue = 3.5m;
            var rateChangeDetector = new RateChangeDetector(options);
            var nbpDataUSD = new NBPData()
            {
                Code = "USD",
                Rates = [new NBPRate()
                {
                    Mid = initValue
                }]
            };
            rateChangeDetector.IsRateChange(nbpDataUSD);

            var nbpDataEUR = new NBPData()
            {
                Code = "EUR",
                Rates = [new NBPRate()
                {
                    Mid = initValue + 0.5m
                }]
            };
            rateChangeDetector.IsRateChange(nbpDataEUR);

            var nbpDataCHF = new NBPData()
            {
                Code = "CHF",
                Rates = [new NBPRate()
                {
                    Mid = initValue + 1m
                }]
            };
            rateChangeDetector.IsRateChange(nbpDataCHF);

            return rateChangeDetector;
        }

    }
}
