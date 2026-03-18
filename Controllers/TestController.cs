using Microsoft.ApplicationInsights;
using Microsoft.AspNetCore.Mvc;

namespace AzureAppInsightsDemo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        private readonly TelemetryClient _telemetryClient;

        public TestController(TelemetryClient telemetryClient)
        {
            _telemetryClient = telemetryClient;
        }

        [HttpGet("login")]
        public IActionResult Login()
        {
            try
            {
                var properties = new Dictionary<string, string>
                {
                    { "UserId", "12345" },
                    { "Feature", "Login" }
                };

                _telemetryClient.TrackEvent("UserLoggedIn", properties);

                // Runtime error
                int number = 0;
                int x = 10 / number;

                return Ok("User login event logged!");
            }
            catch (Exception ex)
            {
                _telemetryClient.TrackException(ex);

                return StatusCode(500, "An error occurred");
            }
        }
    }
}