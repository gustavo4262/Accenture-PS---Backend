using Providers.Contracts.DataTransferObjects;
using Providers.Contracts.Enums;

namespace Providers.Contracts.Interfaces
{
    public interface IProviderSpot
    {
        Task<List<CurrencyDto>> GetListCurrencies();
        Task<RateDto?> GetRate(string tradeCurrency, string toCurrency);
        Task<List<RateVariationDto>> GetRateVariation(string tradeCurrency, string toCurrency, EInterval interval);
    }
}
