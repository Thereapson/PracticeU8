using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace PracticeU8
{
    internal class Shape(string Name, string Color)
    {
        public readonly string name = Name;
        public readonly string color = Color;

        public virtual void GetInfo()
        {
            Console.WriteLine($"My color is {color}, my name is {name}");
        }
    }
}
