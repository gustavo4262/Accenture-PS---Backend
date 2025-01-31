using Providers.Contracts.DataTransferObjects;
using Providers.Contracts.Enums;

namespace Service.Contracts
{
    public interface IRateService
    {
        Task<List<RateDto>> GetRates(string tradeCurrency, string toCurrency);
        Task<List<RateVariationDto>> GetRateVariation(string tradeCurrency, string toCurrency, EProvider providerName, EInterval interval);
    }
}
