using Microsoft.AspNetCore.Mvc;

namespace PortifolioCaio.api.Controllers
{
    public class ProjectsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
