using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using webappp.Models;

namespace webappp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {

        [HttpPost("register")]
        public IActionResult register([FromBody] User model)
        {
            return Ok();
        }
    }
}
