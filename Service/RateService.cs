using Providers.Contracts.DataTransferObjects;
using Providers.Contracts.Interfaces;
using Service.Contracts;
using Exceptions;
using Providers.Contracts.Enums;

namespace Service
{
    public class RateService : IRateService
    {
        private readonly IProvidersFactory _providersFactory;

        public RateService(IProvidersFactory providersFactory)
        {
            _providersFactory = providersFactory;
        }

        public async Task<List<RateDto>> GetRates(string tradeCurrency, string toCurrency)
        {
            tradeCurrency = tradeCurrency.ToUpper();
            toCurrency = toCurrency.ToUpper();

            var tasks = Enum.GetValues<EProvider>()
                            .Select(eprovider => GetRateTradeProvider(eprovider, tradeCurrency, toCurrency))
                            .ToList();

            var allResults = await Task.WhenAll(tasks);

            var uniqueList = allResults
                            .Where(item => item is not null)
                            .Select(s => s!)
                            .OrderByDescending(s => s.Rate)
                            .ToList();
            if (uniqueList.Count > 0)
                uniqueList[0].IsBestRate = true;
            return uniqueList;
        }

        public async Task<List<RateVariationDto>> GetRateVariation(string tradeCurrency, string toCurrency, EProvider eProvider, EInterval eInterval)
        {
            tradeCurrency = tradeCurrency.ToUpper();
            toCurrency = toCurrency.ToUpper();

            var provider = _providersFactory.CreateProvider(eProvider);
            var rateVariation = await provider.GetRateVariation(tradeCurrency, toCurrency, eInterval);
            rateVariation = [.. rateVariation.OrderBy(r => r.DateTime)];
            return rateVariation;
            
        }

        private async Task<RateDto?> GetRateTradeProvider(EProvider eProvider, string tradeCurrency, string toCurrency)
        {
            try
            {
                var provider = _providersFactory.CreateProvider(eProvider);
                var rateDto = await provider.GetRate(tradeCurrency, toCurrency);
                return rateDto;
            }
            catch (NotFoundException)
            {
                return null;
            }
        }
    }
}
