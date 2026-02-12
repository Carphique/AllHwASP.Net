using Microsoft.AspNetCore.Mvc;

namespace AllHwASP.Net.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new
            {
                Message = "Request successful",
                Time = DateTime.UtcNow
            });
        }
    }
}
