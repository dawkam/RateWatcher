using Microsoft.Extensions.Options;

namespace RateWatcher
{
    public class Worker(IOptions<RateWatcherOptions> options, IServiceScopeFactory serivceScope, ILogger<Worker> logger, FileRateHistoryRepository fileRateHistoryRepository, RateChangeDetector rateChangeDetector) : BackgroundService
    {
        protected override async Task ExecuteAsync(CancellationToken cancellationToken)
        {
            var optionsCopy = options.Value;
            try
            {
                var lastRates = await fileRateHistoryRepository.GetNewestRate(cancellationToken);
                rateChangeDetector.InitLastRates(lastRates);
            }
            catch (Exception e) when (!cancellationToken.IsCancellationRequested)
            {
                logger.LogError(e, "Failed to open file");
                throw;
            }

            while (!cancellationToken.IsCancellationRequested)
            {
                await using var scope = serivceScope.CreateAsyncScope();

                var nbp = scope.ServiceProvider.GetRequiredService<NBPClient>();
                foreach (var currency in options.Value.Currency)
                {
                    try
                    {
                        var data = await nbp.GetCurrentRate(currency, cancellationToken);
                        if (data != null)
                        {
                            if (rateChangeDetector.IsRateChange(data))
                            {
                                this.PrintRate(data.Code, data.Rates[0].Mid);

                                await fileRateHistoryRepository.SaveNewRateAsync(data.Code, data.Rates[0].Mid, data.Rates[0].effectiveDate, cancellationToken);
                            }
                        }
                    }
                    catch (Exception e) when (!cancellationToken.IsCancellationRequested)
                    {
                        logger.LogError(e, "Failed to process rate for {Currency}", currency);
                    }
                }
                await Task.Delay(optionsCopy.RefreshInterval, cancellationToken);
            }
        }

        private void PrintRate(string currencyCode, decimal currencyValue)
        {
            try
            {
                logger.LogInformation(message: $"{currencyCode}:{currencyValue}");
            }
            catch (Exception ex)
            {
                logger.LogError("Error getting something fun to say: {Error}", ex);
            }
        }
    }
}
