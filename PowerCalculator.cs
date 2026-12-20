using System;

class Program
{
    static void Main()
    {
        PowerCalculator();
    }

    public static void PowerCalculator()
    {
        Console.WriteLine("Plz enter the base number");
        int basenum = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Plz enter the Power Number");
        int Powernum = Convert.ToInt32(Console.ReadLine());

        double res = NumberPower(basenum, Powernum);
        Console.WriteLine($"Here is ur result : {res}");
        Console.ReadLine();
    }

    public static double NumberPower(double number, int Power)
    {
        double result = 1;
        for (int i = 0; i < Power; i++)
        {
            result = result * number;
        }
        return result;
    }
}
