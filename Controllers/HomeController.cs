using Microsoft.AspNetCore.Mvc;

namespace AzureSecurePortalAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HomeController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetMessage()
        {
            var response = new
            {
                title = "Azure Secure Cloud Portal",
                message = "This message comes from the .NET backend API."
            };

            return Ok(response);
        }
    }
}