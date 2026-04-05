using System;
using System.Runtime.InteropServices;

namespace MathC_
{

    internal class Program
    {
        [DllImport("CppLib.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern IntPtr CreateCalculator();

        [DllImport("CppLib.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void DeleteCalculator(IntPtr obj);

        [DllImport("CppLib.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int Add(IntPtr obj, int a, int b);
        static void Main(string[] args)
        {
            IntPtr calc = CreateCalculator();

            int result = Add(calc, 3, 7);
            Console.WriteLine(result);

            DeleteCalculator(calc);
        }
    }
}
