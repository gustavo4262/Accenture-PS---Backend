using Providers.Contracts.Interfaces;
using Service.Contracts;

namespace Service
{
    public class ServiceManager : IServiceManager
    {
        private readonly Lazy<ICurrencyService> _currencyService;
        private readonly Lazy<IRateService> _rateService;

        public ServiceManager(IProvidersFactory providersFactory)
        {
            _currencyService = new Lazy<ICurrencyService>(() => new CurrencyService(providersFactory));
            _rateService = new Lazy<IRateService>(() => new RateService(providersFactory));
        }

        public ICurrencyService CurrencyService => _currencyService.Value;
        public IRateService RateService => _rateService.Value;
    }
}
