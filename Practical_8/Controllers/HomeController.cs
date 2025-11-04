using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Practical_8.Models;


namespace Practical_8.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult ChooseShape()
        {
            return View();
        }

        public ActionResult DisplayShapes()
        {
            return View();
        }

        // TEST ACTIONS - Add these to see if basic navigation works
        public ActionResult TestCircle()
        {
            return Content("Test Circle Page - This works!");
        }

        public ActionResult TestRectangle()
        {
            return Content("Test Rectangle Page - This works!");
        }
    }
}