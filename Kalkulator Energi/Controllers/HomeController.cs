using Kalkulator_Energi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Diagnostics;

namespace Kalkulator_Energi.Controllers
{
    public class HomeController : Controller
    {
        // Displays the empty form on initial load
        // 1. Displays the form
        
        [HttpGet]
        public IActionResult ElectricalAppliance()
        {
            var model = new ElectricalApplianceModel
            {
                ApplianceNameList = new List<SelectListItem>
                {
                    new SelectListItem { Value = "EA01", Text = "AC" },
                    new SelectListItem { Value = "EA02", Text = "Lamp" },
                    new SelectListItem { Value = "EA03", Text = "Electric Stove" },
                    new SelectListItem { Value = "EA04", Text = "Refrigerator" }
                }
            };

            return View(model);
        }

        // 2. Processes the submitted form
        [HttpPost]
        [ValidateAntiForgeryToken] // Protects against CSRF attacks
        public IActionResult ElectricalAppliance(ElectricalApplianceModel model)
        {
            if (ModelState.IsValid)
            {
                //ViewBag.SuccessMessage = "Thank you! Your message has been sent.";
                return View();
            }

            // If validation fails, reload the form with error messages
            return View(model);
        }


    }
}
