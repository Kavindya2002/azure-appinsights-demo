using Microsoft.AspNetCore.Mvc;

namespace AzureAppInsightsDemo.Controllers
{
    [ApiController]
    [Route("api/test")]
    public class TestController : ControllerBase
    {
        [HttpGet("null-error")]
        public IActionResult NullReferenceError()
        {
            string value = null;
            int length = value.Length;   // NullReferenceException
            return Ok();
        }

        [HttpGet("divide-error")]
        public IActionResult DivideByZeroError()
        {
            int x = 10;
            int y = 0;
            int result = x / y;   // DivideByZeroException
            return Ok();
        }

        [HttpGet("invalid-error")]
        public IActionResult InvalidOperationError()
        {
            throw new InvalidOperationException("Invalid operation occurred");
        }

        [HttpGet("custom-error")]
        public IActionResult CustomError()
        {
            throw new Exception("This is a custom exception");
        }
    }
}