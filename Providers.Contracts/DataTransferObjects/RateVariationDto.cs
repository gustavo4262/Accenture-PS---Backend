namespace Providers.Contracts.DataTransferObjects
{
    public class RateVariationDto
    {
        public DateTime DateTime { get; set; }
        public decimal OpenPrice { get; set; }
        public decimal ClosePrice { get; set; }
        public decimal HighPrice { get; set; }
        public decimal LowPrice { get; set; }
        public decimal Volume { get; set; }

        public RateVariationDto() { }

        public RateVariationDto InvertValuesForInvertedTickers()
        {
            OpenPrice = 1 / OpenPrice;
            ClosePrice = 1 / ClosePrice;
            
            var _auxHighPrice = HighPrice;
            HighPrice = 1 / LowPrice;
            LowPrice = 1 / _auxHighPrice;

            return this;
        }
    }
}
