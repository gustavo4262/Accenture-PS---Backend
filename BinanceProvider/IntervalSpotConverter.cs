using Binance.Net.Enums;
using Exceptions;
using Providers.Contracts.Enums;

namespace Providers.Binance
{
    public static class IntervalSpotConverter
    {
        public static KlineInterval Convert(EInterval interval)
        {
            if (interval.Equals(EInterval.FifteenMinutes))
                return KlineInterval.FifteenMinutes;
            if (interval.Equals(EInterval.OneHour))
                return KlineInterval.OneHour;
            if (interval.Equals(EInterval.OneDay))
                return KlineInterval.OneDay;
            throw new InternalServerErrorException($"Error converting interval of value {interval}");
        }

    }
}
