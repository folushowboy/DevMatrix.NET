using DevMatrix.NET.Models;
using Microsoft.AspNetCore.Mvc;

namespace DevMatrix.NET.Controllers
{
    public class RegistrationController : Controller
    {
        public IActionResult Registration()
        {
            return View();
        }

        public IActionResult SubmitRegistration(RegistrationViewModel model) {
            if (ModelState.IsValid)
            {
                // Process the registration logic here
                return RedirectToAction("Success");
            }
            //If the model is not valid, return the view with the model to display validation errors
            return View("Registration", model);
        }
    }
}
