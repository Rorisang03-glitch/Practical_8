using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Practical_8.Models;


namespace Practical_8.Data
{
    public class ShapeRepository
    {
        private static List<Shape> _shapes = new List<Shape>();
        private static int _nextId = 1;

        public void AddShape(Shape shape)
        {
            _shapes.Add(shape);
        }

        public List<Shape> GetAllShapes()
        {
            return _shapes;
        }

        public void ClearShapes()
        {
            _shapes.Clear();
        }
    }
}