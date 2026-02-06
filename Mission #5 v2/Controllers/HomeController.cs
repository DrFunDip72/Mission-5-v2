using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Mission__5_v2.Models;

namespace Mission__5_v2.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        // GET: /Home/Tutor
        [HttpGet]
        public IActionResult Tutor()
        {
            var model = new TutorViewModel
            {
                Hours = 0,
                HourlyRate = 200.00m
            };
            ViewData["Title"] = "Tutor Calculator";
            return View(model);
        }

        // POST: /Home/Tutor
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Tutor(TutorViewModel model)
        {
            ViewData["Title"] = "Tutor Calculator";

            // server-side validation fallback
            if (model == null)
            {
                ModelState.AddModelError(string.Empty, "Invalid submission.");
                return View(model);
            }

            if (model.Hours <= 0)
            {
                ModelState.AddModelError(nameof(model.Hours), "Please enter a positive number of hours.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            model.Total = (decimal)model.Hours * model.HourlyRate;
            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
