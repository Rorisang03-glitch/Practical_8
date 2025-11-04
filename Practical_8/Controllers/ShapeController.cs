using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Practical_8.Models;
using Practical_8.Data;
using System.Web.Mvc;

namespace Practical_8.Controllers
{
    public class ShapeController : Controller
    {
        // Simple test actions that return plain text
        public ActionResult CreateCircle()
        {
            return Content("Circle creation page - IT WORKS!");
        }

        public ActionResult CreateRectangle()
        {
            return Content("Rectangle creation page - IT WORKS!");
        }

        public ActionResult CreateTriangle()
        {
            return Content("Triangle creation page - IT WORKS!");
        }

        public ActionResult CreateEllipse()
        {
            return Content("Ellipse creation page - IT WORKS!");
        }
    }
}