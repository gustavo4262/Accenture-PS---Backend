using Exceptions;
using Providers.Contracts.DataTransferObjects;
using Providers.Contracts.Enums;
using Providers.Contracts.Interfaces;

namespace Providers.Contracts
{
    public abstract class ProviderSpot : IProviderSpot
    {
        protected IEnumerable<ISpotSymbol> _symbols = [];
        protected EProvider _eprovider;

        public async Task<List<CurrencyDto>> GetListCurrencies()
        {
            await UpdateSymbols();

            var symbols = _symbols
                .SelectMany(s => new[] { s.BaseAsset, s.QuoteAsset })
                .Distinct()
                .Select(s => new CurrencyDto(s))
                .ToList();

            return symbols;
        }

        public async Task<RateDto?> GetRate(string tradeCurrency, string toCurrency)
        {
            await UpdateSymbols();

            var tickerName = GetTicker(tradeCurrency, toCurrency, out var isInverted);
            
            var lastPrice = await GetLastPriceTicker(tickerName);
            if (lastPrice is null)
                return null;

            if (isInverted && lastPrice != 0)
                lastPrice = 1 / lastPrice;

            return new RateDto(_eprovider, (decimal)lastPrice!);
        }

        public async Task<List<RateVariationDto>> GetRateVariation(string tradeCurrency, string toCurrency, EInterval interval)
        {
            await UpdateSymbols();

            var tickerName = GetTicker(tradeCurrency, toCurrency, out var isInverted);
            var datetimeSeries = await GetRateVariation(tickerName, interval);
            if (isInverted)
                datetimeSeries.ForEach(s => s.InvertValuesForInvertedTickers());
            return datetimeSeries;
        }

        private async Task UpdateSymbols()
        {
            if (_symbols.Any())
                return;

            var updatedSymbols = await GetSymbols();
            _symbols = updatedSymbols;
        }

        private string GetTicker(string asset1, string asset2, out bool isInverted)
        {
            foreach (var symbol in _symbols)
            {
                if (symbol.BaseAsset.Equals(asset1) && symbol.QuoteAsset.Equals(asset2))
                {
                    isInverted = false;
                    return symbol.Name;
                }
                else if (symbol.BaseAsset.Equals(asset2) && symbol.QuoteAsset.Equals(asset1))
                {
                    isInverted = true;
                    return symbol.Name;
                }
            }
            throw new NotFoundException($"There is no ticker for assets {asset1} and {asset2} for provider {_eprovider}");
        }
        protected abstract Task<decimal?> GetLastPriceTicker(string tickerName);
        protected abstract Task<IEnumerable<ISpotSymbol>> GetSymbols();
        protected abstract Task<List<RateVariationDto>> GetRateVariation(string ticker, EInterval interval);

    }
}
