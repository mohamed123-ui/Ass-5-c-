using session_5.Enums;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace session_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double radius;
            Console.Write("Enter circle radius: ");
            radius = Convert.ToDouble(Console.ReadLine());

            double area, circumference;
   CalculatorCircal(radius, out area, out circumference);

            Console.WriteLine($"Area = {area}");

            Console.WriteLine($"Circumference = {circumference}");

            ////////////////////////////////
            Console.Write("Enter first number: ");
            double num1 = double.Parse(Console.ReadLine());

            Console.Write("Enter second number: ");
            double num2 = double.Parse(Console.ReadLine());

            Console.Write("Enter operation (+, -, *, /): ");
            char op = char.Parse(Console.ReadLine());

            double result = 0;

            switch (op)
            {
                case '+':
                    result = Add(num1, num2);
                    break;

                case '-':
                    result = Subtract(num1, num2);
                    break;

                case '*':
                    result = Multiply(num1, num2);
                    break;

                case '/':
                    result = Divide(num1, num2);
                    break;

                default:
                    Console.WriteLine("Invalid operation.");
                    return;
            }

            Console.WriteLine("Result = " + result);

        ////q1
        //Console.Write("Enter a day number (1-7): ");

        //if (int.TryParse(Console.ReadLine(), out int number)
        //    && number > 1 && number < 7)
        //{
        //    DayOfWeek day = (DayOfWeek)number;

        //    Console.WriteLine($"Day:{day} " );

        //    switch (day)
        //    {
        //        case DayOfWeek.Saturday:
        //        case DayOfWeek.Friday:
        //            Console.WriteLine("It's the Weekend");
        //            break;

        //        default:
        //            Console.WriteLine("It's a Workday");
        //            break;
        //    }
        //}
        //else
        //{
        //    Console.WriteLine("Invalid input!");
        //}

        ////Array//


        ///q2
        ///

        //    Console.WriteLine("Enter size of Array:");
        //    int size = int.Parse(Console.ReadLine());

        //    int[] array = new int[size];

        //    for (int i = 0; i < array.Length; i++)
        //    {
        //        Console.WriteLine($"Enter element[{i}]:");
        //        array[i] = int.Parse(Console.ReadLine());
        //    }

        //    int sum = 0;
        //    int maxElement = array[0];
        //    int minElement = array[0];

        //    for (int i = 0; i < size; i++)
        //    {
        //        sum += array[i];

        //        if (array[i] > maxElement)
        //            maxElement = array[i];

        //        if (array[i] < minElement)
        //            minElement = array[i];
        //    }

        //    double avg = (double)sum / size;

        //    Console.WriteLine("\nSum = " + sum);
        //    Console.WriteLine("Average = " + avg);
        //    Console.WriteLine("Max = " + maxElement);
        //    Console.WriteLine("Min = " + minElement);

        //    Console.Write("Reverse = ");
        //    for (int i = size - 1; i >= 0; i--)
        //    {
        //        Console.Write(array[i]);
        //        if (i != 0)
        //            Console.Write(", ");
        //    }
        //}
        //}

        //q3

        //        int[,] grades = new int[3, 4];
        //        int totalSum = 0;

        //        for (int i = 0; i < 3; i++)
        //        {
        //            Console.WriteLine($"\nEnter grades for Student {i + 1}:");

        //            for (int j = 0; j < 4; j++)
        //            {
        //                Console.Write($"Subject {j + 1}: ");
        //                grades[i, j] = int.Parse(Console.ReadLine());

        //                totalSum += grades[i, j]; 
        //            }
        //        }

        //        Console.WriteLine("\n--- Student Averages ---");

        //        for (int i = 0; i < 3; i++)
        //        {
        //            int studentSum = 0;

        //            for (int j = 0; j < 4; j++)
        //            {
        //                studentSum += grades[i, j];
        //            }

        //            double studentAvg = (double)studentSum / 4;
        //            Console.WriteLine($"Student {i + 1} Average = {studentAvg}");
        //        }

        //        double classAverage = (double)totalSum / (3 * 4);

        //        Console.WriteLine("\nOverall Class Average = " + classAverage);
        //}
        //Q4
    }

        static double Add(double a, double b)
        {
            return a + b;
        }

        static double Subtract(double a, double b)
        {
            return a - b;
        }

        static double Multiply(double a, double b)
        {
            return a * b;
        }

        static double Divide(double a, double b)
        {
            if (b == 0)
            {
                Console.WriteLine("Error: Cannot divide by zero.");
                return 0;
            }

            return a / b;
        }
    

    }

    //Q5

    static double CalculatorCircal(double r, out double Area, out double circumference)
    {
        double pi = 3.14;
        Area = (pi * r * r);
        circumference = 2 * Math.PI * r;

    }



}