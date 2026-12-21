using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Class7_Functions_array_practice
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //TestingMultiplyNumber();
            //TestingArray();
            //TestingArrayWithLoop(); 

            TestingArrayWithSize();
        }

        // 1. 2 numbers multiply karta hai
        
        public static double MultiplyNumber(float num1, float num2)
        {
            double result = num1 * num2;

            return result;
        }

        // 2. User se 2 numbers lekar multiply karwata hai
        
        public static void TestingMultiplyNumber()
        {
            Console.Write("plz enter number 1 : ");
            float number1 = Convert.ToSingle(Console.ReadLine());

            Console.Write("plz enter number 2 : ");
            float number2 = Convert.ToSingle(Console.ReadLine());

            double result = MultiplyNumber(number1, number2);

            Console.WriteLine("This is the result : {0:F} ", result);

            Console.ReadLine();
        }

        // 3. Array me 5 numbers ka Total nikalta hai
       
        public static void TestingArray()
        {
            int[] number = new int[5];

            number[0] = 10;
            number[1] = 20;
            number[2] = 30;
            number[3] = 40;
            number[4] = 50;

            double result = number[0] + number[1] + number[2] + number[3] + number[4];

            Console.WriteLine($"Total : {result}");

            Console.ReadLine();
        }

        // 4. Loop se har number ko 2 se multiply karke Total nikalta hai
       
        public static void TestingArrayWithLoop()
        {
            int[] number = new int[5];

            number[0] = 10;
            number[1] = 20;
            number[2] = 30;
            number[3] = 40;
            number[4] = 50;

            double result = 0;

            for (int i = 0; i < number.Length; i++)
            {
                result = result + MultiplyNumber(number[i], 2);
            }

            Console.WriteLine($" Total : {result}");
            Console.ReadLine();

        }

        // 5. User se Size lekar numbers ka Total nikalta hai
        public static void TestingArrayWithSize()
        {
            Console.WriteLine("plz enter the size of Array : ");
            int size = Convert.ToInt32(Console.ReadLine());

            int[] number = new int[size];

            double result = 0;

            for (int i = 0; i<number.Length; i++)
            {
                Console.WriteLine("plz enter the Number : ");
                number[i] = Convert.ToInt32(Console.ReadLine());

                result = result+ number[i];

            }
            Console.WriteLine($"Total : {result}");
            Console.ReadLine();


        }
    }
}
