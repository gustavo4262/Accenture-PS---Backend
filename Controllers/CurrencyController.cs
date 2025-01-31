using Controllers.ResponseType;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Service.Contracts;

namespace Controllers
{
    [ApiController]
    [Route("api")]
    public class CurrencyController : ControllerBase
    {
        private readonly IServiceManager _serviceManager;

        public CurrencyController(IServiceManager serviceManager) =>
            _serviceManager = serviceManager;

        [HttpGet("currencies")]
        [ProducesResponseType(type: typeof(ApiResponse<List<string>>), statusCode: StatusCodes.Status200OK)]
        [ResponseCache(CacheProfileName = "120SecondsDuration")]
        public async Task<ActionResult> Currencies()
        {
            var currencies = await _serviceManager.CurrencyService.GetListCurrencies();
            return Ok(currencies);
        }

    }
}
