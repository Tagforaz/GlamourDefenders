using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Reflection;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Lab_05._09._2025.Helpers
{
    internal class Helper
    {
        public static void Loji(int number)
        {
            int sum = 0;
            int current = number;
            while (current > 0)
            {
                sum += current % 10;
                current /= 10;
            }

            if (sum == 10)
                Console.WriteLine("bingo");
            else
                Console.WriteLine(sum);
        }
        public static void FizzBuzz()
        {
            int n = 15;
            for (int i = 1; i <= n; i++)
            {
                if (i % 3 == 0 && i % 5 == 0)
                    Console.Write("FizzBuzz ");
                else if (i % 3 == 0)
                    Console.Write("Fizz ");
                else if (i % 5 == 0)
                    Console.Write("Buzz ");
                else
                    Console.Write(i + " ");
            }
        }
        public static void NoComment(int number)
        {

            string[] test = { "Even", "Odd" };
            Console.WriteLine(test[number % 2]);
        }
        public static void OddEven(int number)
        {

            if (number % 2 == 0)
                Console.WriteLine("Even");
            else
                Console.WriteLine("Odd");
        }
        public static void WithWhile(int[] arr)
        {
            int sum = 0;
            for (int i = 0; i < arr.Length; i++)
            {
                sum += arr[i];
            }
            Console.WriteLine(sum);
        }

        public static void Withoutwhile(int[] arr, int index, int sum)
        {
            if (index == arr.Length)
            {
                Console.WriteLine(sum);
                return;
            }

            Withoutwhile(arr, index + 1, sum + arr[index]);
        }



        public static int Task15(int n)
        {
            if (n == 0) return 1;
            return n * Task15(n - 1);
        }

        public static void Task16(int n)
        {
            int result = 1;
            for (int i = 1; i <= n; i++) result *= i;
            Console.WriteLine(result);
        }


        public static void Task17(string input)
        {
            int balance = 0;
            foreach (char c in input)
            {
                if (c == '(') balance++;
                if (c == ')') balance--;
                if (balance < 0) break;
            }
            Console.WriteLine(balance == 0 ? "Duzgun" : "Sehv");
        }


        public static void Task18(string input, int shift)
        {
            string result = "";
            foreach (char c in input)
            {
                char shifted = (char)(c - shift);
                result += shifted;
            }
            Console.WriteLine(result);
        }



        public static void Task19(int n)
        {
            string result = "";
            while (n > 0)
            {
                result = (n % 2) + result;
                n /= 2;
            }
            Console.WriteLine(result);
        }


        public static void Task20(int n)
        {
            string result = "";
            while (n > 0)
            {
                result = (n % 2) + result;
                n /= 2;
            }
            Console.WriteLine(result);
        }


        public static void Task21(string a, string b)
        {
            string sortedA = new string(a.OrderBy(c => c).ToArray());
            string sortedB = new string(b.OrderBy(c => c).ToArray());


            if (sortedA == sortedB) Console.WriteLine("Anaqradir");
            else Console.WriteLine("Anaqram deyil");
        }

        public static void ConstantsFirst(string word)
        {
            string input = "Glamour";
            string vowels = "glmr";

            string consonantsPart = "";
            string vowelsPart = "";

            foreach (char c in input)
            {
                if (vowels.Contains(c))
                    vowelsPart += c;
                else
                    consonantsPart += c;
            }

            string result = consonantsPart + vowelsPart;
            Console.WriteLine(result);
        }

        public static int FindMaxDifference(int[] arr)
        {
            int[] numbers = { 2, 5, 1, 9 };

            int result = FindMaxDifference(numbers);
            Console.WriteLine(result);
            int maxDiff = 0;

            for (int i = 0; i < arr.Length - 1; i++)
            {
                int diff = Math.Abs(arr[i + 1] - arr[i]);
                if (diff > maxDiff)
                    maxDiff = diff;
            }

            return maxDiff;
        }


        public void FindTripletsSum15(int[] arr)
        {
            int[] numbers = new[] { 3, 4, 8, 9, 1, 2, 5, 7 };
            FindTripletsSum15(numbers);

            for (int i = 0; i < arr.Length; i++)
            {
                for (int j = i + 1; j < arr.Length; j++)
                {
                    for (int k = j + 1; k < arr.Length; k++)
                    {
                        if (arr[i] + arr[j] + arr[k] == 15)
                        {

                            Console.WriteLine($"[{arr[i]},{arr[j]}, {arr[k]}");
                        }




                    }

                }
            }
        }
        public static void SquareMethod(int num, int n)
        {
            //Verilmis ededin n ci dereceden kokunu tapan method


            for (int i = 1; i <= num / 2; i++)
            {
                int product = 1;
                bool isSquare = false;
                for (int j = 0; j < n; j++)
                {
                    product *= i;
                }
                if (product != num)
                {
                    isSquare = true;

                }
                if (!isSquare)
                {
                    Console.WriteLine($"Koku {i}dir");
                }
            }




        }
        public static void Polindrom(string[] arr)
        {
            //3)Polindrom olub olmamasi

            for (int i = 0; i < arr.Length; i++)
            {
                bool isNotPolindrom = false;
                for (int j = 0; j < arr[i].Length; j++)
                {
                    if (arr[i][j] != arr[i][arr[i].Length - j - 1])
                    {
                        isNotPolindrom = true;
                    }
                }
                if (!isNotPolindrom)
                {
                    Console.WriteLine(arr[i]);
                }
            }

        }
        public static void GetSubtraction(int[] arr)
        {
            int sum1 = 0;
            int sum2 = 0;
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] % 2 == 0)
                {
                    sum1++;
                }
                if (arr[i] % 2 != 0)
                {
                    sum2++;
                }
            }
            Console.WriteLine(sum1 - sum2);
        }
    }
}




