using Binance.Net.Objects.Models.Spot;
using Providers.Contracts.Interfaces;

namespace Providers.Binance
{
    public class BinanceSpotSymbolAdapter : ISpotSymbol
    {
        private readonly BinanceSymbol _binanceSymbol;

        public BinanceSpotSymbolAdapter(BinanceSymbol binanceSymbol)
        {
            _binanceSymbol = binanceSymbol;
        }

        public string Name => _binanceSymbol.Name;
        public string BaseAsset => _binanceSymbol.BaseAsset;
        public string QuoteAsset => _binanceSymbol.QuoteAsset;
    }
}
