
namespace Service.Contracts
{
    public interface IServiceManager
    {
        ICurrencyService CurrencyService { get; }
        IRateService RateService { get; }
    }
}
