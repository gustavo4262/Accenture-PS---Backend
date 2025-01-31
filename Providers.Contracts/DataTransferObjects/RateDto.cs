using Providers.Contracts.Enums;

namespace Providers.Contracts.DataTransferObjects
{
    public class RateDto
    {
        public int ID {  get; set; }
        public string Exchange {  get; set; }
        public decimal Rate { get; set; }
        public bool IsBestRate { get; set; } = false;

        public RateDto(EProvider eProvider, decimal rate)
        {
            ID = (int)eProvider;
            Exchange = eProvider.ToString();
            Rate = rate;
        }

    }
}
