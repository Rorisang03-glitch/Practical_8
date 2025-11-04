using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace Practical_8.Models
{
    public class Rectangle : Shape
    {
        [Required(ErrorMessage = "Width is required")]
        [Range(1, 450, ErrorMessage = "Width must be between 1 and 450")]
        public int Width { get; set; }

        [Required(ErrorMessage = "Height is required")]
        [Range(1, 450, ErrorMessage = "Height must be between 1 and 450")]
        public int Height { get; set; }

        public override double GetArea()
        {
            return Width * Height;
        }

        public override string GetSVG()
        {
            return $"<rect x='{X}' y='{Y}' width='{Width}' height='{Height}' fill='{FillColor}' stroke='{StrokeColor}' stroke-width='{StrokeWidth}' />";
        }
    }
}