using System;

class Program
{
    static void Main()
    {
        float principal, rate, time, simpleInterest;

        Console.Write("Enter Principal Amount: ");
        principal = Convert.ToSingle(Console.ReadLine());

        Console.Write("Enter Rate of Interest: ");
        rate = Convert.ToSingle(Console.ReadLine());

        Console.Write("Enter Time (in years): ");
        time = Convert.ToSingle(Console.ReadLine());
        simpleInterest = (principal * rate * time) / 100;

       
        Console.WriteLine("Simple Interest = " + simpleInterest);
    }
}
