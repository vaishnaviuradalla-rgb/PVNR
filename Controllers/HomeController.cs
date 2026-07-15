using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PVNR_VETERINARY.Models;

namespace PVNR_VETERINARY.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult HomePage()
        {
            return View();
        }
        public IActionResult ContactUs()
        {
            return View();
        }
    }
}
