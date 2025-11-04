using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace Practical_8.Models
{
    public class Circle : Shape
    {
        [Required(ErrorMessage = "Radius is required")]
        [Range(1, 225, ErrorMessage = "Radius must be between 1 and 225")]
        public int Radius { get; set; }

        public override double GetArea()
        {
            return Math.PI * Radius * Radius;
        }

        public override string GetSVG()
        {
            return $"<circle cx='{X}' cy='{Y}' r='{Radius}' fill='{FillColor}' stroke='{StrokeColor}' stroke-width='{StrokeWidth}' />";
        }
    }
}