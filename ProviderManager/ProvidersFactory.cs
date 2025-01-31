using Providers.Binance;
using Providers.Bybit;
using Providers.Coinbase;
using Providers.Contracts.Enums;
using Providers.Contracts.Interfaces;
using Providers.OKX;

namespace Providers.Factory
{
    public class ProvidersFactory : IProvidersFactory
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly Dictionary<EProvider, Type> _providerTypes;

        public ProvidersFactory(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;

            _providerTypes = new Dictionary<EProvider, Type>
            {
                {EProvider.Binance, typeof(BinanceSpotProvider) },
                {EProvider.Bybit, typeof(BybitSpotProvider) },
                {EProvider.Coinbase, typeof(CoinbaseSpotProvider) },
                {EProvider.OKX, typeof(OKXSpotProvider) },
            };
        }

        public IProviderSpot CreateProvider(EProvider name)
        {
            if (_providerTypes.TryGetValue(name, out var providerType))
            {
                return (IProviderSpot)_serviceProvider.GetService(providerType)!;
            }
            throw new ArgumentException($"No provider found for name '{name}'.");
        }
        public List<EProvider> GetAllProviderNames()
        {
            return new List<EProvider>(_providerTypes.Keys);
        }
    }
}
