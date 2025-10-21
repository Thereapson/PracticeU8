using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeU8
{
    internal class ShapeCalculator
    {
        public static double CalculateArea(Shape shape)
        {
            switch (shape)
            {
                case Rectangle rectangle:
                    return rectangle.SideB * rectangle.SideA;
                case Circle circle:
                    return circle.radius * 2;
                default:
                    throw new ArgumentException("The shape is not supported");
            }
           
        }
    }
}