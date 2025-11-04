using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace Practical_8.Models
{
    public class Triangle : Shape
    {
        [Required(ErrorMessage = "Side A is required")]
        [Range(1, 450, ErrorMessage = "Side A must be between 1 and 450")]
        public int SideA { get; set; }

        [Required(ErrorMessage = "Side B is required")]
        [Range(1, 450, ErrorMessage = "Side B must be between 1 and 450")]
        public int SideB { get; set; }

        [Required(ErrorMessage = "Side C is required")]
        [Range(1, 450, ErrorMessage = "Side C must be between 1 and 450")]
        public int SideC { get; set; }

        public override double GetArea()
        {
            // Using Heron's formula
            double s = (SideA + SideB + SideC) / 2.0;
            return Math.Sqrt(s * (s - SideA) * (s - SideB) * (s - SideC));
        }

        public override string GetSVG()
        {
            // Calculate triangle points (equilateral triangle for simplicity)
            int x1 = X;
            int y1 = Y + SideA;
            int x2 = X + SideB;
            int y2 = Y + SideA;
            int x3 = X + (SideC / 2);
            int y3 = Y;

            return $"<polygon points='{x1},{y1} {x2},{y2} {x3},{y3}' fill='{FillColor}' stroke='{StrokeColor}' stroke-width='{StrokeWidth}' />";
        }
    }
}