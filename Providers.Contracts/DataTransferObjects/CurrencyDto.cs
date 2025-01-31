namespace Providers.Contracts.DataTransferObjects
{
    public class CurrencyDto
    {
        public string Name { get; set; }
        public CurrencyDto(string name)
        {
            Name = name;
        }

        public override bool Equals(object? obj)
        {
            return obj is CurrencyDto other && Name == other.Name;
        }

        public override int GetHashCode()
        {
            return Name != null ? Name.GetHashCode() : 0;
        }

    }
}
