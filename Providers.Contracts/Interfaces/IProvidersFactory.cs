using Providers.Contracts.Enums;

namespace Providers.Contracts.Interfaces
{
    public interface IProvidersFactory
    {
        IProviderSpot CreateProvider(EProvider name);

        List<EProvider> GetAllProviderNames();
    }
}
