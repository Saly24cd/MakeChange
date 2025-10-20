using System.ComponentModel;
using static System.Console; 

namespace MakeChange
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int value, twenties, tens, fives, ones; 

            WriteLine("Enter a monetary value in whole dollars: ");
            value = Convert.ToInt32(ReadLine());

            twenties = value / 20; 
            tens = (value % 20) / 10;
            fives = ((value % 20) % 10) / 5;
            ones = ((value % 20) % 10) % 5;

            WriteLine("{0} dollars ---", value);
            WriteLine("twenties: {0}, tens: {1}, fives: {2}, ones: {3}", twenties, tens, fives, ones);
        }
    }
}
