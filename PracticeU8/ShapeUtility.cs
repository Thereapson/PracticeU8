using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeU8
{
    internal class ShapeUtility
    {
        public static List<Shape> FilterShapes(List<Shape> shapes, double minArea, double maxArea)
        {
            return shapes.Where( a=>
            {
                double area = ShapeCalculator.CalculateArea(a);
                return area > minArea && maxArea > area;
            }).ToList();
        }

        public static List<Shape> FilterShapes(List<Shape> shapes, string infoPart)
        {
            return shapes.Where( a =>
            
              a.name.Contains(infoPart) || a.color.Contains(infoPart)
            ).ToList();
        }
    }
}
