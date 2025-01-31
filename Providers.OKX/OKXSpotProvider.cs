using Providers.Contracts.DataTransferObjects;
using Providers.Contracts.Interfaces;
using OKX.Net.Clients;
using OKX.Net.Enums;
using Providers.Contracts;
using CryptoExchange.Net.CommonObjects;
using OKX.Net.Objects.Public;
using Exceptions;
using Providers.Contracts.Enums;

namespace Providers.OKX
{
    public class OKXSpotProvider : ProviderSpot
    {
        private readonly OKXRestClient _client;

        public OKXSpotProvider()
        {
            _client = new OKXRestClient();
            _eprovider = EProvider.OKX;
        }
        protected override async Task<decimal?> GetLastPriceTicker(string tickerName)
        {
            var tickerResult = await _client.UnifiedApi.ExchangeData.GetTickerAsync(tickerName);
            if (!tickerResult.Success)
                return null;
            var lastPrice = tickerResult.Data.LastPrice;
            return lastPrice;
        }

        protected override async Task<IEnumerable<ISpotSymbol>> GetSymbols()
        {
            var exchangeInfo = await _client.UnifiedApi.ExchangeData.GetSymbolsAsync(InstrumentType.Spot);
            if (!exchangeInfo.Success)
                throw new InternalServerErrorException($"Error conecting to server of {_eprovider}");
            var updatedSymbols = exchangeInfo.Data.Select(s => new OKXSpotSymbolAdapter(s));
            return updatedSymbols;
        }

        protected override async Task<List<RateVariationDto>> GetRateVariation(string ticker, EInterval interval)
        {
            var klineInterval = IntervalSpotConverter.Convert(interval);

            var datetimeSeries = await _client.UnifiedApi.ExchangeData.GetKlinesAsync(
                symbol: ticker,
                period: klineInterval
            );

            var adjustedSeries = datetimeSeries.Data
                .Select(s => new RateVariationDto()
                {
                    DateTime = s.Time,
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
