using Controllers.ResponseType;
using Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Providers.Contracts.DataTransferObjects;
using Providers.Contracts.Enums;
using Service.Contracts;
using System;

namespace Controllers
{
    [ApiController]
    [Route("api")]
    public class RateController : ControllerBase
    {
        private readonly IServiceManager _serviceManager;
        public RateController(IServiceManager serviceManager) =>
            _serviceManager = serviceManager;

        [HttpGet("rates")]
        [ProducesResponseType(type: typeof(ApiResponse<RateDto>), statusCode:StatusCodes.Status200OK)]
        [ProducesResponseType(type: typeof(ApiResponse), statusCode: StatusCodes.Status400BadRequest)]
        [ProducesResponseType(type: typeof(ApiResponse), statusCode:StatusCodes.Status404NotFound)]
        public async Task<ActionResult> Rates(string? tradeCurrency, string? toCurrency)
        {
            if (tradeCurrency is null)
                throw new BadRequestException("Parameter tradeCurrency is required.");
            if (toCurrency is null)
                throw new BadRequestException("Parameter tradeCurrency is required.");

            var rates = await _serviceManager.RateService.GetRates(tradeCurrency, toCurrency);
            return Ok(rates);
        }

        [HttpGet("rate-variation")]
        [ProducesResponseType(type: typeof(ApiResponse<List<RateVariationDto>>), statusCode: StatusCodes.Status200OK)]
        [ProducesResponseType(type: typeof(ApiResponse), statusCode: StatusCodes.Status400BadRequest)]
        [ProducesResponseType(type: typeof(ApiResponse), statusCode: StatusCodes.Status404NotFound)]
        [ResponseCache(CacheProfileName = "120SecondsDuration")]
        public async Task<ActionResult> RateVariation(string? tradeCurrency, string? toCurrency, string? provider, string? interval)
        {
            if (tradeCurrency is null)
                throw new BadRequestException("Parameter tradeCurrency is required.");
            if (toCurrency is null)
                throw new BadRequestException("Parameter toCurrency is required.");
            if (Enum.TryParse(interval, true, out EInterval eInterval))
            {
                if (Enum.TryParse(provider, true, out EProvider eProvider))
                {
                    var rates = await _serviceManager.RateService.GetRateVariation(tradeCurrency, toCurrency, eProvider, eInterval);
                    return Ok(rates);
                }
                if (provider is null)
                    throw new BadRequestException($"Parameter tradeCurrency is required.");
                var supportedProviders = String.Join(",", Enum.GetValues<EProvider>());
                throw new BadRequestException($"Provider {provider} is not supported. Must be one of the following [{supportedProviders}].");
            }
            if (interval is null)
                throw new BadRequestException($"Parameter tradeCurrency is required. ");
            
            var supportedIntervals = String.Join(",", Enum.GetValues<EInterval>());
            throw new BadRequestException($"Interval {interval} is not supported. Must be one of the following [{supportedIntervals}].");
        }
    }
}
