using System;

namespace LabWork
{
    class CubicPolynomial
    {
        private readonly double _a3;
        private readonly double _a2;
        private readonly double _a1;
        private readonly double _a0;

        public CubicPolynomial(double a3, double a2, double a1, double a0)
        {
            _a3 = a3;
            _a2 = a2;
            _a1 = a1;
            _a0 = a0;
        }

        public double CalculateAt(double x)
        {
            return _a3 * Math.Pow(x, 3) + _a2 * Math.Pow(x, 2) + _a1 * x + _a0;
        }

        public double FindMinimumOnInterval(double start, double end, double epsilon)
        {
            double minVal = Math.Min(CalculateAt(start), CalculateAt(end));
            double A = 3 * _a3;
            double B = 2 * _a2;
            double C = _a1;

            if (Math.Abs(A) < epsilon)
            {
                if (Math.Abs(B) > epsilon)
                {
                    double x = -C / B;
                    if (x >= start && x <= end)
                        minVal = Math.Min(minVal, CalculateAt(x));
                }
            }
            else
            {
                double discriminant = B * B - 4 * A * C;
                if (discriminant >= 0)
                {
                    double x1 = (-B + Math.Sqrt(discriminant)) / (2 * A);
                    double x2 = (-B - Math.Sqrt(discriminant)) / (2 * A);
                    if (x1 >= start && x1 <= end) minVal = Math.Min(minVal, CalculateAt(x1));
                    if (x2 >= start && x2 <= end) minVal = Math.Min(minVal, CalculateAt(x2));
                }
            }
            return minVal;
        }

        public override string ToString() => $"{_a3}x³ + {_a2}x² + {_a1}x + {_a0}";
    }

    class Result
    {
        public static void Execute()
        {
            try
            {
                Console.OutputEncoding = System.Text.Encoding.UTF8;
                Console.Write("Введіть n: ");
                int n = int.Parse(Console.ReadLine());
                CubicPolynomial[] polynomials = new CubicPolynomial[n];

                for (int i = 0; i < n; i++)
                {
                    Console.WriteLine($"\nМногочлен #{i + 1}:");
                    Console.Write("a3: "); double a3 = double.Parse(Console.ReadLine());
                    Console.Write("a2: "); double a2 = double.Parse(Console.ReadLine());
                    Console.Write("a1: "); double a1 = double.Parse(Console.ReadLine());
                    Console.Write("a0: "); double a0 = double.Parse(Console.ReadLine());
                    polynomials[i] = new CubicPolynomial(a3, a2, a1, a0);
                }

                Console.Write("\nВведіть a: "); double start = double.Parse(Console.ReadLine());
                Console.Write("Введіть b: "); double end = double.Parse(Console.ReadLine());
                Console.Write("Введіть epsilon: "); double eps = double.Parse(Console.ReadLine());

                double globalMin = double.MaxValue;
                CubicPolynomial bestPoly = null;

                foreach (var poly in polynomials)
                {
                    double currentMin = poly.FindMinimumOnInterval(start, end, eps);
                    Console.WriteLine($"Многочлен [{poly}] мінімум: {currentMin:F4}");
                    if (currentMin < globalMin) { globalMin = currentMin; bestPoly = poly; }
                }

                Console.WriteLine($"\nНайменше значення: {globalMin:F4}");
                Console.WriteLine($"Об'єкт: {bestPoly}");
            }
            catch (Exception ex) { Console.WriteLine($"Error: {ex.Message}"); }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Result.Execute();
            Console.WriteLine("Натисніть будь-яку клавішу...");
            Console.ReadKey();
        }
    }
}