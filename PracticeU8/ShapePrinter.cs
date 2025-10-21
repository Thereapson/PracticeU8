using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeU8
{
    internal class ShapePrinter
    {
        public static void PrintInfo(Shape shape)
        {
            try
            {
                shape.GetInfo();
                double area = ShapeCalculator.CalculateArea(shape);
                Console.WriteLine($"Area is: {area}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Console.WriteLine("Finished calucating process");
            }
        }

        public static void PrintInfo(List<Shape> shapes) {
            /*
             * It is possible to create a method with the same name becouse c# identifies the type of parameter to select what method to use.
             * There are 3 ways to overload a method.
             *  1) Changhing type of parameters (int val) -> (string val)
             *  2) Changing amount of parameters (int val) -> (int val, double value)
             *  3) Changing parameters order (int val, double value) -> (Double value, int val)
             */
            foreach (Shape shape in shapes) {
                shape.GetInfo();
            }
        }
    }
}