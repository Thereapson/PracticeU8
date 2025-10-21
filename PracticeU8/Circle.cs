using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeU8
{
    internal class Circle(string Name, string Color, double Radius): Shape(Name,Color)
    {
        public readonly double radius = Radius;
        public override void GetInfo()
        {
            Console.WriteLine($"My color is {Color}, my name is {Name}, my radius is {radius}");
        }
    }
}