namespace C__Basics_3
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    namespace Assignment04_CSharpBasics
    {
        class Program
        {
            static void Main(string[] args)
            {
                Console.WriteLine("=== Assignment 04 - CSharp Basics : Demo Run ===\n");

                #region Question 1
                int a = 5;
                Console.WriteLine($"Before PassByValue: a = {a}");
                PassByValue(a);
                Console.WriteLine($"After PassByValue: a = {a}\n");

                Console.WriteLine($"Before PassByRef: a = {a}");
                PassByRef(ref a);
                Console.WriteLine($"After PassByRef: a = {a}\n");
                #endregion

                #region Question 2
                Person p = new Person { Name = "Ali" };
                Console.WriteLine($"Before ModifyPersonByValue: Name = {p.Name}");
                ModifyPersonByValue(p);
                Console.WriteLine($"After ModifyPersonByValue: Name = {p.Name}\n");

                p = new Person { Name = "Ali" };
                Console.WriteLine($"Before ReplacePersonByValue: Name = {p.Name}");
                ReplacePersonByValue(p);
                Console.WriteLine($"After ReplacePersonByValue: Name = {p.Name}\n");

                p = new Person { Name = "Ali" };
                Console.WriteLine($"Before ReplacePersonByRef: Name = {p.Name}");
                ReplacePersonByRef(ref p);
                Console.WriteLine($"After ReplacePersonByRef: Name = {p.Name}\n");
                #endregion

                #region Question 3
                var (totalSum, net) = FourParamOperations(10, 5, 3, 2);
                Console.WriteLine($"Inputs: 10,5,3,2 -> TotalSum = {totalSum}, (a+b)-(c+d) = {net}\n");
                #endregion

                #region Question 4
                int num = 25;
                Console.WriteLine($"Enter a number: {num}");
                Console.WriteLine($"The sum of the digits of the number {num} is: {SumOfDigits(num)}\n");
                #endregion

                #region Question 5
                Console.WriteLine($"Is 17 prime? {IsPrime(17)}");
                Console.WriteLine($"Is 18 prime? {IsPrime(18)}\n");
                #endregion

                #region Question 6
                int[] arr = { 4, 7, 1, 9, 2 };
                MinMaxArray(arr, out int min, out int max);
                Console.WriteLine($"Array: [{string.Join(',', arr)}] -> Min = {min}, Max = {max}\n");
                #endregion

                #region Question 7
                Console.WriteLine($"Factorial of 6 is {FactorialIterative(6)}\n");
                #endregion

                #region Question 8
                string s = "hello";
                Console.WriteLine($"Before: {s}");
                string modified = ChangeChar(s, 1, 'a');
                Console.WriteLine($"After: {modified}\n");
                #endregion

                #region Question 9
                Console.WriteLine($"Array: [{string.Join(',', arr)}] -> Sum = {SumArray(arr)}\n");
                #endregion

                #region Question 10
                int[] a1 = { 1, 4, 6 };
                int[] a2 = { 2, 3, 5 };
                var merged = MergeSortedArrays(a1, a2);
                Console.WriteLine($"Merged: [{string.Join(',', merged)}]\n");
                #endregion

                #region Question 11
                int[] freqArr = { 1, 2, 2, 3, 1, 2 };
                var freq = FrequencyCount(freqArr);
                foreach (var kv in freq)
                    Console.WriteLine($"Value {kv.Key} => Frequency {kv.Value}");
                Console.WriteLine();
                #endregion

                #region Question 12
                Console.WriteLine($"Array: [{string.Join(',', arr)}] -> Min = {arr.Min()}, Max = {arr.Max()}\n");
                #endregion

                #region Question 13
                int[] arrFor2nd = { 5, 7, 2, 9, 9, 4 };
                Console.WriteLine($"Array: [{string.Join(',', arrFor2nd)}] -> Second Largest = {SecondLargest(arrFor2nd)}\n");
                #endregion

                #region Question 14
                int[] example = { 7, 0, 0, 0, 0, 5, 6, 7, 5, 0, 7, 5, 3 };
                Console.WriteLine($"Array: [{string.Join(',', example)}] -> Longest distance = {LongestDistanceBetweenEqual(example)}\n");
                #endregion

                #region Question 15
                string input1 = "this is a test";
                Console.WriteLine($"Input: \"{input1}\" -> Output: \"{ReverseWords(input1)}\"");
                Console.WriteLine();
                #endregion

                #region Question 16
                int rows = 2, cols = 3;
                int[,] first = new int[rows, cols] { { 1, 2, 3 }, { 4, 5, 6 } };
                int[,] second = new int[rows, cols];
                Copy2DArray(first, second);
                Console.WriteLine("Second array after copy:");
                Print2DArray(second);
                Console.WriteLine();
                #endregion

                #region Question 17
                PrintArrayReverse(arr);
                Console.WriteLine();
                #endregion

                Console.WriteLine("\n=== End of Demo ===");
            }

            #region Question 1
            static void PassByValue(int x) { x = 100; }
            static void PassByRef(ref int x) { x = 100; }
            #endregion

            #region Question 2
            class Person { public string Name { get; set; } }
            static void ModifyPersonByValue(Person person) { person.Name = "Modified"; }
            static void ReplacePersonByValue(Person person) { person = new Person { Name = "ReplacedLocally" }; }
            static void ReplacePersonByRef(ref Person person) { person = new Person { Name = "ReplacedWithRef" }; }
            #endregion

            #region Question 3
            static (int totalSum, int net) FourParamOperations(int a, int b, int c, int d)
            {
                int sumAll = a + b + c + d;
                int net = (a + b) - (c + d);
                return (sumAll, net);
            }
            #endregion

            #region Question 4
            static int SumOfDigits(int number)
            {
                number = Math.Abs(number);
                int sum = 0;
                while (number > 0)
                {
                    sum += number % 10;
                    number /= 10;
                }
                return sum;
            }
            #endregion

            #region Question 5
            static bool IsPrime(int n)
            {
                if (n <= 1) return false;
                if (n <= 3) return true;
                if (n % 2 == 0) return false;
                int r = (int)Math.Sqrt(n);
                for (int i = 3; i <= r; i += 2)
                    if (n % i == 0) return false;
                return true;
            }
            #endregion

            #region Question 6
            static void MinMaxArray(int[] arr, out int min, out int max)
            {
                if (arr == null || arr.Length == 0)
                {
                    min = max = 0;
                    return;
                }
                min = int.MaxValue;
                max = int.MinValue;
                foreach (int v in arr)
                {
                    if (v < min) min = v;
                    if (v > max) max = v;
                }
            }
            #endregion

            #region Question 7
            static long FactorialIterative(int n)
            {
                if (n < 0) throw new ArgumentException("Negative factorial not defined.");
                long res = 1;
                for (int i = 2; i <= n; i++) res *= i;
                return res;
            }
            #endregion

            #region Question 8
            static string ChangeChar(string input, int index, char newChar)
            {
                char[] arr = input.ToCharArray();
                arr[index] = newChar;
                return new string(arr);
            }
            #endregion

            #region Question 9
            static int SumArray(int[] arr)
            {
                int sum = 0;
                foreach (int v in arr) sum += v;
                return sum;
            }
            #endregion

            #region Question 10
            static int[] MergeSortedArrays(int[] a, int[] b)
            {
                int n = a.Length, m = b.Length;
                int[] res = new int[n + m];
                int i = 0, j = 0, k = 0;
                while (i < n && j < m)
                {
                    if (a[i] <= b[j]) res[k++] = a[i++];
                    else res[k++] = b[j++];
                }
                while (i < n) res[k++] = a[i++];
                while (j < m) res[k++] = b[j++];
                return res;
            }
            #endregion

            #region Question 11
            static Dictionary<int, int> FrequencyCount(int[] arr)
            {
                var dict = new Dictionary<int, int>();
                foreach (int v in arr)
                {
                    if (dict.ContainsKey(v)) dict[v]++;
                    else dict[v] = 1;
                }
                return dict;
            }
            #endregion

            #region Question 13
            static int? SecondLargest(int[] arr)
            {
                if (arr == null || arr.Length < 2) return null;
                int? largest = null, second = null;
                foreach (int v in arr)
                {
                    if (largest == null || v > largest)
                    {
                        second = largest;
                        largest = v;
                    }
                    else if (v != largest && (second == null || v > second))
                    {
                        second = v;
                    }
                }
                return second;
            }
            #endregion

            #region Question 14
            static int LongestDistanceBetweenEqual(int[] arr)
            {
                var firstIndex = new Dictionary<int, int>();
                int maxDistance = 0;
                for (int i = 0; i < arr.Length; i++)
                {
                    int val = arr[i];
                    if (!firstIndex.ContainsKey(val)) firstIndex[val] = i;
                    else
                    {
                        int distance = i - firstIndex[val] - 1;
                        if (distance > maxDistance) maxDistance = distance;
                    }
                }
                return maxDistance;
            }
            #endregion

            #region Question 15
            static string ReverseWords(string line)
            {
                var parts = line.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                Array.Reverse(parts);
                return string.Join(" ", parts);
            }
            #endregion

            #region Question 16
            static void Copy2DArray(int[,] source, int[,] dest)
            {
                int r1 = source.GetLength(0), c1 = source.GetLength(1);
                for (int i = 0; i < r1; i++)
                    for (int j = 0; j < c1; j++)
                        dest[i, j] = source[i, j];
            }

            static void Print2DArray(int[,] arr)
            {
                int r = arr.GetLength(0), c = arr.GetLength(1);
                for (int i = 0; i < r; i++)
                {
                    for (int j = 0; j < c; j++)
                        Console.Write(arr[i, j] + "\t");
                    Console.WriteLine();
                }
            }
            #endregion

            #region Question 17
            static void PrintArrayReverse(int[] arr)
            {
                Console.Write("Array in reverse: ");
                for (int i = arr.Length - 1; i >= 0; i--)
                    Console.Write(arr[i] + (i == 0 ? "" : ","));
                Console.WriteLine();
            }
            #endregion
        }
    }

}
