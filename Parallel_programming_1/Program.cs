using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Parallel_programming_1
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- ЗАДАНИЕ 1 ---");
            Task1();

            Console.WriteLine("\n--- ЗАДАНИЕ 2 ---");
            Task2();

            Console.WriteLine("\n--- ЗАДАНИЕ 3 ---");
            Task3();

            Console.WriteLine("\n--- ЗАДАНИЕ 4 ---");
            Task4();

            Console.ReadLine();
        }

        // Задание 1
        static void Task1()
        {
            // Способ 1 - через метод Start
            Task task1 = new Task(() =>
            {
                Console.WriteLine($"Способ 1: {DateTime.Now}");
            });
            task1.Start();

            // Способ 2 - через Task.Factory.StartNew
            Task task2 = Task.Factory.StartNew(() =>
            {
                Console.WriteLine($"Способ 2: {DateTime.Now}");
            });

            // Способ 3 - через Task.Run
            Task task3 = Task.Run(() =>
            {
                Console.WriteLine($"Способ 3: {DateTime.Now}");
            });

            Task.WaitAll(task1, task2, task3);
        }

        // Задание 2
        static void Task2()
        {
            Task<List<int>> task = Task.Run(() => FindPrimes(0, 1000));
            task.Wait(); 

            Console.WriteLine($"Найдено простых чисел: {task.Result.Count}");
            Console.WriteLine("Первые 10 простых чисел:");
            for (int i = 0; i < Math.Min(10, task.Result.Count); i++)
            {
                Console.Write(task.Result[i] + " ");
            }
            Console.WriteLine();
        }

        // Задание 3
        static void Task3()
        {
            Task<List<int>> task = Task.Run(() => FindPrimes(100, 500));
            task.Wait(); 

            Console.WriteLine($"Найдено простых чисел в диапазоне [100, 500]: {task.Result.Count}");
            Console.WriteLine("Первые 5 простых чисел:");
            for (int i = 0; i < Math.Min(5, task.Result.Count); i++)
            {
                Console.Write(task.Result[i] + " ");
            }
            Console.WriteLine();
        }

        // Задание 4
        static void Task4()
        {
            int[] numbers = { 5, 2, 8, 1, 9, 3, 7, 4, 6, 2, 8, 1 };
            Console.WriteLine("Массив: " + string.Join(", ", numbers));

            Task<double>[] tasks = new Task<double>[4];

            tasks[0] = Task.Run(() => FindMin(numbers));
            tasks[1] = Task.Run(() => FindMax(numbers));
            tasks[2] = Task.Run(() => FindAverage(numbers));
            tasks[3] = Task.Run(() => FindSum(numbers));

            Task.WaitAll(tasks);

            Console.WriteLine($"Минимум: {tasks[0].Result}");
            Console.WriteLine($"Максимум: {tasks[1].Result}");
            Console.WriteLine($"Среднее: {tasks[2].Result:F2}");
            Console.WriteLine($"Сумма: {tasks[3].Result}");
        }

        // Вспомогательные методы
        static List<int> FindPrimes(int start, int end)
        {
            List<int> primes = new List<int>();
            for (int i = start; i <= end; i++)
            {
                if (IsPrime(i))
                {
                    primes.Add(i);
                }
            }
            return primes;
        }

        static bool IsPrime(int number)
        {
            if (number < 2) return false;
            if (number == 2) return true;
            if (number % 2 == 0) return false;

            for (int i = 3; i * i <= number; i += 2)
            {
                if (number % i == 0) return false;
            }
            return true;
        }

        static double FindMin(int[] numbers)
        {
            int min = numbers[0];
            foreach (int num in numbers)
            {
                if (num < min) min = num;
            }
            return min;
        }

        static double FindMax(int[] numbers)
        {
            int max = numbers[0];
            foreach (int num in numbers)
            {
                if (num > max) max = num;
            }
            return max;
        }

        static double FindAverage(int[] numbers)
        {
            double sum = 0;
            foreach (int num in numbers)
            {
                sum += num;
            }
            return sum / numbers.Length;
        }

        static double FindSum(int[] numbers)
        {
            double sum = 0;
            foreach (int num in numbers)
            {
                sum += num;
            }
            return sum;
        }
    }
}
