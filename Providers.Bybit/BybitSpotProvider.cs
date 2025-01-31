using Providers.Contracts.Interfaces;
using Bybit.Net.Clients;
using Providers.Contracts.DataTransferObjects;
using Providers.Contracts;
using Bybit.Net.Enums;
using Providers.Contracts.Enums;

namespace Providers.Bybit
{
    public class BybitSpotProvider : ProviderSpot
    {
        private readonly BybitRestClient  _client;
        public BybitSpotProvider()
        {
            _client = new BybitRestClient();
            _eprovider = EProvider.Bybit;
        }

        protected override async Task<decimal?> GetLastPriceTicker(string tickerName)
        {
            var tickerResult = await _client.V5Api.ExchangeData.GetSpotTickersAsync(tickerName);
            if (!tickerResult.Success)
                return null;
            var lastPrice = tickerResult.Data.List.First().LastPrice;
            return lastPrice;
        }

        protected override async Task<IEnumerable<ISpotSymbol>> GetSymbols()
        {
            var exchangeInfo = await _client.V5Api.ExchangeData.GetSpotSymbolsAsync();
            if (!exchangeInfo.Success)
                throw new NotImplementedException();
            var updatedSymbols = exchangeInfo.Data.List.Select(s => new BybitSpotSymbolAdapter(s));
            return updatedSymbols;
        }

        protected override async Task<List<RateVariationDto>> GetRateVariation(string ticker, EInterval interval)
        {
            var klineInterval = IntervalSpotConverter.Convert(interval);

            var datetimeSeries = await _client.V5Api.ExchangeData.GetKlinesAsync(
                category: Category.Spot,
                symbol: ticker,
                interval: klineInterval
             );

            var adjustedSeries = datetimeSeries.Data.List
                .Select(s => new RateVariationDto()
                {
                    DateTime = s.StartTime,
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
