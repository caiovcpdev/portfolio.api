using Microsoft.AspNetCore.Mvc;
using PortifolioCaio.api.Services;

namespace PortifolioCaio.api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProfileController : Controller
    {
        private readonly ProfileService _service;
        public ProfileController(ProfileService service)
        {
            _service = service;
        }
        [HttpGet]
        public IActionResult GetProfile() => Ok(_service.GetProfile());
    }
}
