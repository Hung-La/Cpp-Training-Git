using System;
using System.Runtime.InteropServices;


namespace GeometryC_
{
    internal class Program
    {

        [DllImport("Geometry.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern double Area(double w, double h);
        static void Main(string[] args)
        {
            double s = Area(10, 5);
            Console.WriteLine("Area = " + s);

            Console.ReadLine();
        }
    }
}
