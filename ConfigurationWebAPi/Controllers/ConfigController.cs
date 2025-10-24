using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace ConfigurationWebAPi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ConfigController : ControllerBase
    {
        private readonly IConfiguration _config;
        private readonly MySettings _optionsSettings;
        public ConfigController(IConfiguration config,IOptions<MySettings> options)
        {
            _config = config;
            _optionsSettings = options.Value;
        }

        [HttpGet]
        public IActionResult GetConfig()
        {
            var manualSettings = new
            {
                ApplicationName = _config["MySettings:ApplicationName"],
                Version = _config["MySettings:Version"],
                MaxItems = int.Parse(_config["MySettings:MaxItems"] ?? "0")
            };

            // Options pattern
            var optionsSettings = _optionsSettings;

            return Ok(new
            {
                Manual = manualSettings,
                Options = optionsSettings
            });
        }
    }
}
