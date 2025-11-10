using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace nonvoidmethodcalculator
{
    class Calculator
    {
        internal int Add(int a, int b)
        {
            int res = a + b;
            return res;
        }
        internal int Sub(int a, int b)
        {
            int res = a - b;
            return res;
        }
        internal int Mul(int a, int b)
        {
            int res = a * b;
            return res;
        }
        internal int Div(int a, int b)
        {
            int res = a / b;
            return res;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter first number:");
            int a = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter second number:");
            int b = int.Parse(Console.ReadLine());
            Calculator calc = new Calculator();
            int res = calc.Add(a, b);
            Console.WriteLine("Addition: " + res);
            int sres = calc.Sub(a, b);
            Console.WriteLine("Subtraction: " + sres);
            int mres = calc.Mul(a, b);
            Console.WriteLine("Multiplication: " + mres);
            int dres = calc.Div(a, b);
            Console.WriteLine("Division: " + dres);
        }
    }
}
