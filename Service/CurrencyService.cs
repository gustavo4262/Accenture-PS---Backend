using Providers.Contracts.DataTransferObjects;
using Providers.Contracts.Interfaces;
using Service.Contracts;
using Providers.Contracts.Enums;

namespace Service
{
    public class CurrencyService : ICurrencyService
    {
        private readonly IProvidersFactory _providersFactory;

        public CurrencyService(IProvidersFactory providersFactory)
        {
            _providersFactory = providersFactory;
        }

        public async Task<List<string>> GetListCurrencies()
        {
            var tasks = Enum.GetValues<EProvider>()
                            .Select(eprovider => GetListCurrencyProvider(eprovider))
                            .ToList();

            var allResults = await Task.WhenAll(tasks);

            var uniqueList = allResults
                                .SelectMany(result => result)
                                .Select(currency => currency.Name)
                                .Distinct()
                                .ToList();

            return uniqueList;
        }

        private async Task<List<CurrencyDto>> GetListCurrencyProvider(EProvider eProvider)
        {
            var provider = _providersFactory.CreateProvider(eProvider);
            var currenciesList = await provider.GetListCurrencies();
            return currenciesList;
        }
    }
}
