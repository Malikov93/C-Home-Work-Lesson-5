// using System;

// class Task1
// {
//     static int EvenCount(int n)
//     {
//         int cnt = 0;
//         while (n > 0)
//         {
//             int d = n % 10;
//             if (d != 0 && d % 2 == 0) cnt++; 
//             n /= 10;
//         }
//         return cnt;
//     }

//     static int OddCount(int n)
//     {
//         int cnt = 0;
//         while (n > 0)
//         {
//             int d = n % 10;
//             if (d % 2 != 0) cnt++;
//             n /= 10;
//         }
//         return cnt;
//     }

//     static int ZeroCount(int n)
//     {
//         int cnt = 0;
//         if (n == 0) return 1;
//         while (n > 0)
//         {
//             if (n % 10 == 0) cnt++;
//             n /= 10;
//         }
//         return cnt;
//     }

//     static int DigitCount(int n)
//     {
//         if (n == 0) return 1;
//         int cnt = 0;
//         while (n > 0) { cnt++; n /= 10; }
//         return cnt;
//     }

//     static int MinDigit(int n)
//     {
//         int min = 9;
//         if (n == 0) return 0;
//         while (n > 0)
//         {
//             int d = n % 10;
//             if (d < min) min = d;
//             n /= 10;
//         }
//         return min;
//     }

//     static int MaxDigit(int n)
//     {
//         int max = 0;
//         if (n == 0) return 0;
//         while (n > 0)
//         {
//             int d = n % 10;
//             if (d > max) max = d;
//             n /= 10;
//         }
//         return max;
//     }

//     static int SumDigit(int n)
//     {
//         int s = 0;
//         while (n > 0) { s += n % 10; n /= 10; }
//         return s;
//     }

//     static void Main()
//     {
//         // Example input: 12043
//         int n = int.Parse(Console.ReadLine().Trim());
//         Console.WriteLine($"Even : {EvenCount(n)}");
//         Console.WriteLine($"Odd : {OddCount(n)}");
//         Console.WriteLine($"Zeros : {ZeroCount(n)}");
//         Console.WriteLine($"Digits : {DigitCount(n)}");
//         Console.WriteLine($"Min : {MinDigit(n)}");
//         Console.WriteLine($"Max : {MaxDigit(n)}");
//         Console.WriteLine($"Sum of Digits: {SumDigit(n)}");
//     }
// }


// using System;

// class CheckGradeProgram
// {
//     static char CheckGrade(int grade)
//     {
//         if (grade >= 90 && grade <= 100) return 'A';
//         else if (grade >= 80) return 'B';
//         else if (grade >= 70) return 'C';
//         else if (grade >= 60) return 'D';
//         else return 'F';
//     }

//     static void Main()
//     {
//         int grade = int.Parse(Console.ReadLine().Trim());
//         Console.WriteLine(CheckGrade(grade));
//     }
// }

// using System;

// class Task3
// {
//     static void Main()
//     {
//         // Input:
//         // first line N
//         // second line N numbers (space separated)
//         int N = int.Parse(Console.ReadLine().Trim());
//         string[] parts = Console.ReadLine().Trim().Split(new[]{' ','\t'}, StringSplitOptions.RemoveEmptyEntries);
//         int[] a = new int[N];
//         for (int i = 0; i < N; i++) a[i] = int.Parse(parts[i]);

//         int pos = 0, neg = 0, zeros = 0, even = 0, odd = 0;
//         int max = a[0], min = a[0], sum = 0;
//         for (int i = 0; i < N; i++)
//         {
//             int v = a[i];
//             if (v > 0) pos++;
//             else if (v < 0) neg++;
//             else zeros++;

//             if (v % 2 == 0) even++;
//             else odd++;

//             if (v > max) max = v;
//             if (v < min) min = v;
//             sum += v;
//         }

//         Console.WriteLine($"Negative = {neg}");
//         Console.WriteLine($"Positive = {pos}");
//         Console.WriteLine($"Zeros = {zeros}");
//         Console.WriteLine($"Even = {even}");
//         Console.WriteLine($"Odd = {odd}");
//         Console.WriteLine($"Max = {max}");
//         Console.WriteLine($"Min = {min}");
//         Console.WriteLine($"Sum of Digits = {sum}");
//     }
// }


// using System;

// class EvenIndexElements
// {
//     static void Main()
//     {
//         int n = int.Parse(Console.ReadLine().Trim());
//         string[] parts = Console.ReadLine().Trim().Split(new[]{' ','\t'}, StringSplitOptions.RemoveEmptyEntries);
//         for (int i = 0; i < n; i += 2)
//         {
//             if (i > 0) Console.Write(" ");
//             Console.Write(parts[i]);
//         }
//         Console.WriteLine();
//     }
// }


// using System;

// class Task5
// {
//     static void Main()
//     {
//         int n = int.Parse(Console.ReadLine().Trim());
//         string[] parts = Console.ReadLine().Trim().Split(new[]{' ','\t'}, StringSplitOptions.RemoveEmptyEntries);
//         int count = 0;
//         for (int i = 1; i < n; i++)
//         {
//             int prev = int.Parse(parts[i-1]);
//             int cur = int.Parse(parts[i]);
//             if (cur > prev) count++;
//         }
//         Console.WriteLine(count);
//     }
// }


// using System;
// using System.Collections.Generic;

// class Task6
// {
//     static void Main()
//     {
//         int n = int.Parse(Console.ReadLine().Trim());
//         string[] parts = Console.ReadLine().Trim().Split(new[]{' ','\t'}, StringSplitOptions.RemoveEmptyEntries);
//         int[] a = new int[n];
//         Dictionary<int,int> freq = new Dictionary<int,int>();
//         for (int i = 0; i < n; i++)
//         {
//             a[i] = int.Parse(parts[i]);
//             if (!freq.ContainsKey(a[i])) freq[a[i]] = 0;
//             freq[a[i]]++;
//         }

//         bool first = true;
//         for (int i = 0; i < n; i++)
//         {
//             if (freq[a[i]] > 1)
//             {
//                 if (!first) Console.Write(" ");
//                 Console.Write(a[i]);
//                 first = false;
//             }
//         }
//         Console.WriteLine();
//     }
// }


// using System;

// class Task7
// {
//     static void Main()
//     {
//         // Input format (example):
//         // From = 2
//         // To = 3
//         // We'll allow both "From = 2" style or simply two numbers.
//         string line1 = Console.ReadLine();
//         string line2 = Console.ReadLine();
//         int x, y;
//         if (line1.Contains("="))
//         {
//             x = int.Parse(line1.Split('=')[1].Trim());
//             y = int.Parse(line2.Split('=')[1].Trim());
//         }
//         else
//         {
//             x = int.Parse(line1.Trim());
//             y = int.Parse(line2.Trim());
//         }

//         for (int i = x; i <= y; i++)
//         {
//             Console.WriteLine("-------------------------------");
//             for (int j = 1; j <= 10; j++)
//             {
//                 Console.WriteLine($"{i}x{j}= {i*j}");
//             }
//         }
//         Console.WriteLine("-----------------------------");
//     }
// }


// using System;

// class CalculatorProgram
// {
//     static double Sum(double a, double b) => a + b;
//     static double Subtract(double a, double b) => a - b;
//     static double Multiplication(double a, double b) => a * b;
//     static double Division(double a, double b)
//     {
//         if (b == 0) throw new DivideByZeroException("Division by zero");
//         return a / b;
//     }

//     static void Main()
//     {
//         // Accept common formats. Example lines:
//         // The first number is: 3
//         // The operation is: +
//         // The second number is: 1
//         string line1 = Console.ReadLine();
//         string line2 = Console.ReadLine();
//         string line3 = Console.ReadLine();

//         double a = double.Parse(line1.Split(':')[1].Trim());
//         char op = line2.Split(':')[1].Trim()[0];
//         double b = double.Parse(line3.Split(':')[1].Trim());

//         double res = 0;
//         switch (op)
//         {
//             case '+': res = Sum(a,b); break;
//             case '-': res = Subtract(a,b); break;
//             case '*': res = Multiplication(a,b); break;
//             case '/': res = Division(a,b); break;
//             default:
//                 Console.WriteLine("Unknown operation");
//                 return;
//         }

//         // If both inputs were integers, print without decimals if possible:
//         if (Math.Abs(res - Math.Round(res)) < 1e-9) Console.WriteLine($"{a} {op} {b} = {Convert.ToInt64(Math.Round(res))}");
//         else Console.WriteLine($"{a} {op} {b} = {res}");
//     }
// }


// using System;

// class PowerRecursion
// {
//     static long Power(long x, int n)
//     {
//         if (n == 0) return 1;
//         if (n == 1) return x;
//         long half = Power(x, n / 2);
//         if (n % 2 == 0) return half * half;
//         else return x * half * half;
//     }

//     static void Main()
//     {
//         Console.Write("Input the base value : ");
//         long baseVal = long.Parse(Console.ReadLine().Trim());
//         Console.Write("Input the exponent : ");
//         int exp = int.Parse(Console.ReadLine().Trim());
//         long res = Power(baseVal, exp);
//         Console.WriteLine($"The value of {baseVal} to the power of {exp} is : {res}");
//     }
// }


// using System;

// class FibonacciRec
// {
//     static int Fib(int n)
//     {
//         if (n == 0) return 0;
//         if (n == 1) return 1;
//         return Fib(n-1) + Fib(n-2);
//     }

//     static void Main()
//     {
//         Console.Write("Input number of terms for the Fibonacci series : ");
//         int n = int.Parse(Console.ReadLine().Trim());
//         Console.Write("The Fibonacci series of " + n + " terms is : ");
//         for (int i = 0; i < n; i++)
//         {
//             Console.Write(Fib(i));
//             if (i < n-1) Console.Write(" ");
//         }
//         Console.WriteLine();
//     }
// }
