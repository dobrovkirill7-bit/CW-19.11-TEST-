using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Text;

namespace CW_19._11__TEST_
{
    internal class Calculate
    {
        public int _num1 {  get; set; }
        public int _num2 {  get; set; }

        public Calculate(int num1, int num2)
        {
            _num1 = num1;
            _num2 = num2;
        }

        public void Plus()
        {
            Console.WriteLine($"Plus: {_num1 + _num2}");
        }

        public void Minus()
        {
            Console.WriteLine($"Minusс: {_num1 - _num2}");
        }

        public void Multi()
        {
            Console.WriteLine($"Multi: {_num1 * _num2}");
        }

        public void Div()
        {
            if (_num2 == 0)
            {
                throw new Exception("mustnt be a 0 for div");
            }
            else
            {
                Console.WriteLine($"Div: {_num1 / _num2}");
            }
        }

        public void Procent()
        {
            Console.WriteLine($"Procent: {_num1 % _num2}");
        }

        public void Stepen()
        {
            Console.WriteLine($"Stepen: {Math.Pow(_num1,_num2)}");
        }

        public void Print()
        {
            Console.WriteLine("Calculator menu");
            Console.WriteLine("Choose 1-5");
            Console.WriteLine("1 - Plus");
            Console.WriteLine("2 - Minus");
            Console.WriteLine("3 - Multi");
            Console.WriteLine("4 - Div");
            Console.WriteLine("5 - Procent");
            Console.WriteLine("6 - Stepen");
        }
    }
}
