using Providers.Contracts.DataTransferObjects;

namespace Service.Contracts
{
    public interface ICurrencyService
    {
        Task<List<string>> GetListCurrencies();
    }
}
