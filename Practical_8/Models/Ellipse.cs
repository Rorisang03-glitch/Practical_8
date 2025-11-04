using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

using System.ComponentModel.DataAnnotations;

namespace Practical_8.Models
{
    public class Ellipse : Shape
    {
        [Required(ErrorMessage = "Radius X is required")]
        [Range(1, 225, ErrorMessage = "Radius X must be between 1 and 225")]
        public int RadiusX { get; set; }

        [Required(ErrorMessage = "Radius Y is required")]
        [Range(1, 225, ErrorMessage = "Radius Y must be between 1 and 225")]
        public int RadiusY { get; set; }

        public override double GetArea()
        {
            return Math.PI * RadiusX * RadiusY;
        }

        public override string GetSVG()
        {
            return $"<ellipse cx='{X}' cy='{Y}' rx='{RadiusX}' ry='{RadiusY}' fill='{FillColor}' stroke='{StrokeColor}' stroke-width='{StrokeWidth}' />";
        }
    }
}