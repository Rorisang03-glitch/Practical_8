using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

using System.ComponentModel.DataAnnotations;

namespace Practical_8.Models
{
    public abstract class Shape
    {
        [Required(ErrorMessage = "Description is required")]
        [StringLength(50, ErrorMessage = "Description cannot exceed 50 characters")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Fill color is required")]
        public string FillColor { get; set; }

        [Required(ErrorMessage = "Stroke color is required")]
        public string StrokeColor { get; set; }

        [Required(ErrorMessage = "Stroke width is required")]
        [Range(1, 10, ErrorMessage = "Stroke width must be between 1 and 10")]
        public int StrokeWidth { get; set; }

        [Required(ErrorMessage = "X coordinate is required")]
        [Range(0, 450, ErrorMessage = "X coordinate must be between 0 and 450")]
        public int X { get; set; }

        [Required(ErrorMessage = "Y coordinate is required")]
        [Range(0, 450, ErrorMessage = "Y coordinate must be between 0 and 450")]
        public int Y { get; set; }

        public abstract double GetArea();
        public abstract string GetSVG();
    }
}