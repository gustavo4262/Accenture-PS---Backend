
using Coinbase.Net.Objects.Models;
using Providers.Contracts.Interfaces;

namespace Providers.Coinbase
{
    public class CoinbaseSpotSymbolAdapter : ISpotSymbol
    {
        private readonly CoinbaseSymbol _symbol;

        public CoinbaseSpotSymbolAdapter(CoinbaseSymbol symbol)
        {
            _symbol = symbol;
        }

        public string Name => _symbol.DisplayName;
        public string BaseAsset => _symbol.BaseAsset;
        public string QuoteAsset => _symbol.QuoteAsset;
    }
}
