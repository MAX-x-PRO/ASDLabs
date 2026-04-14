using System;

namespace ASDLabs
{
    internal class Lab1
    {
        private struct Result
        {
            public double Term;
            public double Sum;
        }


        private static void RecDescent(int i, int n, double x, double f_curr, ref double sum)
        {
            sum += f_curr;
            if (i < n)
            {
                double f_next = -f_curr * x * (3.0 * (i + 1) - 5.0) / (3.0 * (i + 1) - 3.0);
                RecDescent(i + 1, n, x, f_next, ref sum);
            }
        }

        private static Result RecReturn(int i, double x)
        {
            if (i == 1)
            {
                return new Result { Term = 1.0, Sum = 1.0 };
            }

            Result prev = RecReturn(i - 1, x);
            double currentTerm = -prev.Term * x * (3.0 * i - 5.0) / (3.0 * i - 3.0);
            return new Result { Term = currentTerm, Sum = prev.Sum + currentTerm };
        }

        private static double RecMixed(int i, int n, double x, double f_curr)
        {
            double sum = f_curr;
            if (i < n)
            {
                double f_next = -f_curr * x * (3.0 * (i + 1) - 5.0) / (3.0 * (i + 1) - 3.0);
                sum += RecMixed(i + 1, n, x, f_next);
            }
            return sum;
        }

        private static double CyclicMethod(int n, double x)
        {
            double sum = 1.0;
            double term = 1.0;
            for (int i = 2; i <= n; i++)
            {
                term = -term * x * (3.0 * i - 5.0) / (3.0 * i - 3.0);
                sum += term;
            }
            return sum;
        }

        public static void TestLab1(int n, double x)
        {
            double sum1 = 0.0;
            RecDescent(1, n, x, 1.0, ref sum1);

            Result res2 = RecReturn(n, x);
            double sum3 = RecMixed(1, n, x, 1.0);
            double sumCyclic = CyclicMethod(n, x);
            double reference = 1.0 / Math.Pow(1.0 + x, 1.0 / 3.0);

            Console.WriteLine($"--- Testing for n = {n}, x = {x} ---");
            Console.WriteLine($"1. Recursive descent:   {sum1:F6}");
            Console.WriteLine($"2. Recursive return:    {res2.Sum:F6}");
            Console.WriteLine($"3. Mixed method:        {sum3:F6}");
            Console.WriteLine($"4. Cyclic method:       {sumCyclic:F6}");
            Console.WriteLine($"Reference value:        {reference:F6}");
            Console.WriteLine($"\nError:                {Math.Abs(sum1 - reference):E}");
        }
    }
}
