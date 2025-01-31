using Providers.Binance;
using Providers.Bybit;
using Providers.Coinbase;
using Providers.OKX;
using Providers.Factory;
using Providers.Contracts.Interfaces;
using Service;
using Service.Contracts;
using AspNetCoreRateLimit;

namespace CryptoTools.Extensions
{
    public static class ServiceExtensions
    {
        public static void ConfigureCors(this IServiceCollection services) =>
            services.AddCors(options =>
            {
                options.AddPolicy("CorsPolicy", builder =>
                    builder.AllowAnyOrigin()
                    .AllowAnyMethod()
                    .AllowAnyOrigin()
                    .AllowAnyHeader());
            });

        public static void ConfigureProviders(this IServiceCollection services)
        {
            services.AddTransient<BinanceSpotProvider>();
            services.AddTransient<BybitSpotProvider>();
            services.AddTransient<CoinbaseSpotProvider>();
            services.AddTransient<OKXSpotProvider>();
            services.AddSingleton<IProvidersFactory, ProvidersFactory>();
        }

        public static void ConfigureServiceManager(this IServiceCollection services) =>
            services.AddScoped<IServiceManager, ServiceManager>();

        public static void ConfigureResponseCaching(this IServiceCollection services) =>
            services.AddResponseCaching();

        public static void ConfigureRateLimitingOptions(this IServiceCollection services)
        {
            var rateLimitRules = new List<RateLimitRule>
            {
                new RateLimitRule
                {
                    Endpoint = "*",
                    Limit = 100,
                    Period = "10m"
                }
            };

            services.Configure<IpRateLimitOptions>(opt => { opt.GeneralRules = rateLimitRules; });
            services.AddSingleton<IRateLimitCounterStore, MemoryCacheRateLimitCounterStore>();
            services.AddSingleton<IIpPolicyStore, MemoryCacheIpPolicyStore>();
            services.AddSingleton<IRateLimitConfiguration, RateLimitConfiguration>();
            services.AddSingleton<IProcessingStrategy, AsyncKeyLockProcessingStrategy>();
        }

    }
}
