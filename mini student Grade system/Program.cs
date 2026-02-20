using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mini_Student_Grade_system
{
    internal class Program
    {
        enum Grads
        {
            A,B, C, D, F,
        }
        static Grads GetGrade(int score)
        {
            if (score >= 90)
                return Grads.A;
            else if (score >= 80)
                return Grads.B;
            else if (score >= 70)
                return Grads.C;
            else if (score >= 60)
                return Grads.D;
            else
                return Grads.F;
        }
        static double CalculateAverage(int[] scores)
        {
            int sum = 0;

            foreach (int score in scores)
            {
                sum += score;
            }

            return (double)sum / scores.Length;
        }
        static void GetMinMax(int[] scores, out int min, out int max)
        {
            min = scores[0];
            max = scores[0];

            foreach (int score in scores)
            {
                if (score < min)
                    min = score;

                if (score > max)
                    max = score;
            }
        }
        static void Main(string[] args)
        {

            int[] scores = new int[5];
            for (int i = 0; i < scores.Length; i++)
            {
                Console.WriteLine($"enter scor For Student [{i}]: ");
                scores[i] = int.Parse( Console.ReadLine() ); 
            }
            for (int i = 0; i < scores.Length; i++)
            {
                Grads grade = GetGrade(scores[i]);
                Console.WriteLine($"Student {i + 1}: Score = {scores[i]}, Grade = {grade}");
            }
            double AVGscore= CalculateAverage(scores);
            int min, max;
            GetMinMax(scores, out min, out max);
            Console.WriteLine($"Average Score = {AVGscore:F2}");
            Console.WriteLine($"Minimum Score = {min}");
            Console.WriteLine($"Maximum Score = {max}");


        }
    }
}
