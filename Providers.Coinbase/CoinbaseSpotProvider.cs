using Providers.Contracts.Interfaces;
using Coinbase.Net.Clients;
using Providers.Contracts;
using Providers.Contracts.Enums;
using Providers.Contracts.DataTransferObjects;
using CryptoExchange.Net.CommonObjects;

namespace Providers.Coinbase
{
    public class CoinbaseSpotProvider : ProviderSpot
    {
        private readonly CoinbaseRestClient _client;

        public CoinbaseSpotProvider()
        {
            _client = new CoinbaseRestClient();
            _eprovider = EProvider.Coinbase;
        }

        protected override async Task<decimal?> GetLastPriceTicker(string tickerName)
        {
            var tickerResult = await _client.AdvancedTradeApi.ExchangeData.GetSymbolAsync(tickerName);
            if (!tickerResult.Success)
                return null;
            var lastPrice = tickerResult.Data.LastPrice;
            return lastPrice;
        }

        protected override async Task<IEnumerable<ISpotSymbol>> GetSymbols()
        {
            var exchangeInfo = await _client.AdvancedTradeApi.ExchangeData.GetSymbolsAsync();
            if (!exchangeInfo.Success)
                throw new NotImplementedException();
            var updatedSymbols = exchangeInfo.Data.Select(s => new CoinbaseSpotSymbolAdapter(s));
            return updatedSymbols;
        }
        protected override async Task<List<RateVariationDto>> GetRateVariation(string ticker, EInterval interval)
        {
            var klineInterval = IntervalSpotConverter.Convert(interval);

            var datetimeSeries = await _client.AdvancedTradeApi.ExchangeData.GetKlinesAsync(
                symbol: ticker,
                klineInterval: klineInterval
            );

            var adjustedSeries = datetimeSeries.Data
                .Select(s => new RateVariationDto()
                {
                    DateTime = s.OpenTime,
                    OpenPrice = s.OpenPrice,
                    ClosePrice = s.ClosePrice,
                    HighPrice = s.HighPrice,
                    LowPrice = s.LowPrice,
                    Volume = s.Volume
                })
                .ToList();
            return adjustedSeries;
        }
    }
}
