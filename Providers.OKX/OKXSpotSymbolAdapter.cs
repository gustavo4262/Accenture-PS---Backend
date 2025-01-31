
using OKX.Net.Objects.Public;
using Providers.Contracts.Interfaces;

namespace Providers.OKX
{
    public class OKXSpotSymbolAdapter : ISpotSymbol
    {
        private readonly OKXInstrument _symbol;

        public OKXSpotSymbolAdapter(OKXInstrument symbol)
        {
            _symbol = symbol;
        }

        public string Name => _symbol.Symbol;
        public string BaseAsset => _symbol.BaseAsset;
        public string QuoteAsset => _symbol.QuoteAsset;
    }
}
