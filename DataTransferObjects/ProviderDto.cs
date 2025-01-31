using Providers.Contracts;

namespace DataTransferObjects
{
    public record ProviderDto
    {
        public int ID { get; set; }
        public string Label { get; set; }
        public ProviderDto(EProvider eProvider)
        {
            this.ID = (int) eProvider;
            this.Label = eProvider.ToString();
        }
    }
}
