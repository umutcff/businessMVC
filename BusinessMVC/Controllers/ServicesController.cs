using Microsoft.AspNetCore.Mvc;

namespace BusinessMVC.Controllers
{
    public class ServicesController:Controller
    {
        public IActionResult Index()
        {
            return View("Index");
        }

    }
}
