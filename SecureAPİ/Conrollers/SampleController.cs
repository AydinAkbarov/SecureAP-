using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SecureApiDemo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SampleController : ControllerBase
    {
        [HttpGet("public")]
        public IActionResult Public() => Ok("Hər kəs görə bilər");

        [Authorize]
        [HttpGet("private")]
        public IActionResult Private() => Ok("Yalnız autentifikasiya edilmiş istifadəçilər görə bilər");
    }
}