
using Bybit.Net.Objects.Models.V5;
using Providers.Contracts.Interfaces;

namespace Providers.Bybit
{
    public class BybitSpotSymbolAdapter : ISpotSymbol
    {
        private readonly BybitSpotSymbol _symbol;

        public BybitSpotSymbolAdapter(BybitSpotSymbol symbol)
        {
            _symbol = symbol;
        }

        public string Name => _symbol.Name;
        public string BaseAsset => _symbol.BaseAsset;
        public string QuoteAsset => _symbol.QuoteAsset;
    }
}
