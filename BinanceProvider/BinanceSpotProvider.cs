using Binance.Net.Clients;
using Providers.Contracts.Interfaces;
using Providers.Contracts;
using Exceptions;
using Providers.Contracts.DataTransferObjects;
using Providers.Contracts.Enums;
using CryptoExchange.Net.CommonObjects;

namespace Providers.Binance
{
    public class BinanceSpotProvider : ProviderSpot
    {
        private readonly BinanceRestClient _client;
        
        public BinanceSpotProvider() 
        {
            _eprovider = EProvider.Binance;
            _client = new BinanceRestClient();
        }

        protected override async Task<decimal?> GetLastPriceTicker(string tickerName)
        {
            var tickerResult = await _client.SpotApi.ExchangeData.GetTickerAsync(tickerName);
            if (!tickerResult.Success)
                return null;
            var lastPrice = tickerResult.Data.LastPrice;
            return lastPrice;
        }

        protected override async Task<IEnumerable<ISpotSymbol>> GetSymbols()
        {
            var exchangeInfo = await _client.SpotApi.ExchangeData.GetExchangeInfoAsync();
            if (!exchangeInfo.Success)
                throw new InternalServerErrorException($"Error conecting to server of {_eprovider}");
            var updatedSymbols = exchangeInfo.Data.Symbols.Select(s => new BinanceSpotSymbolAdapter(s));
            return updatedSymbols;
        }

        protected override async Task<List<RateVariationDto>> GetRateVariation(string ticker, EInterval interval)
        {
            var klineInterval = IntervalSpotConverter.Convert(interval);

            var datetimeSeries = await _client.SpotApi.ExchangeData.GetKlinesAsync(
                symbol: ticker,
                interval: klineInterval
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

