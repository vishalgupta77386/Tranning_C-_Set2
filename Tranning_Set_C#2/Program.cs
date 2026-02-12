using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tranning_Set_C_2
{
    interface Ishape
    {
        int Sides { get; }

        double Area { get; }
    }

    class Rectange : Ishape
    {

        public double Length;
        public double Breadth;

        public int Sides => 4;

        public double Area  => Length * Breadth;
    }


    class Square : Ishape
    {
        public double Side;

        public int Sides => 4;

        public double Area => Side * Side;
    }

    class Circle : Ishape
    {
        public double Radius;

        public int Sides => 0;

        public double Area => 3.14 * Radius * Radius;
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Rectange rectObj = new Rectange();
            rectObj.Length = 10;
            rectObj.Breadth = 20;


            Square squrObj = new Square();
            squrObj.Side = 5;

            Circle cirObj = new Circle();
            cirObj.Radius = 6;



            Console.WriteLine("Rectangle area : "  + rectObj.Area + "Side : " + rectObj.Sides);
            Console.WriteLine("Square area : " + squrObj.Area +   "Side : " + squrObj.Sides);
            Console.WriteLine("Circle area : " + cirObj.Area +    "side : " + cirObj.Sides);

        }
    }
}
