namespace Providers.Contracts.Interfaces
{
    public interface ISpotSymbol
    {
        string Name { get; }
        string BaseAsset { get; }
        string QuoteAsset { get; }
    }
}
