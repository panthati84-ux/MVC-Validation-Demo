using System.Web.Mvc;
using MVC_Validation_Demo.Models;

namespace MVC_Validation_Demo.Controllers
{
    public class EmployeeController : Controller
    {
        [HttpGet]
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Create(Employee employee)
        {
            if (ModelState.IsValid)
            {
                return View("Success", employee);
            }

            return View(employee);
        }
    }
}