using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace PracticeU8
{
    internal class Rectangle(string Name, string Color, double SideA, double SideB) : Shape(Name, Color)
    {
        public readonly double SideA = SideA;
        public readonly double SideB = SideB;

        public override void GetInfo()
        {
            Console.WriteLine($"My color is {Color}, my name is {Name}, side A is {SideA}, side B is {SideB}");
        }
    }
}