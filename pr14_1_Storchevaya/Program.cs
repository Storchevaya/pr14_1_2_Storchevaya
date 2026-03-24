using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pr14_1_Storchevaya
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n = 0;
            bool validInput = false;
            while (!validInput)
            {
                Console.Write("Введите целое положительное число n: ");
                string input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("ввод не может быть пустым");
                    continue;
                }
                if (!int.TryParse(input, out n))
                {
                    Console.WriteLine("необходимо ввести целое число");
                    continue;
                }
                if (n <= 0)
                {
                    Console.WriteLine("число должно быть больше 0");
                    continue;
                }
                if (n > 100)
                {
                    Console.Write("Число большое. Вы уверены? (да/нет): ");
                    string answer = Console.ReadLine().ToLower();
                    if (answer != "да" && answer != "yes")
                    {
                        continue;
                    }
                }
                validInput = true;
            }

            try
            {
                Stack<int> stack = new Stack<int>();
                for (int i = 1; i <= n; i++)
                {
                    stack.Push(i);
                }
                Console.WriteLine("--- Информация о стеке ---");
                Console.WriteLine($"Размерность стека: {stack.Count}");
                if (stack.Count > 0)
                {
                    Console.WriteLine($"Верхний элемент стека: {stack.Peek()}");
                }
                Console.WriteLine($"Размерность стека: {stack.Count}");
                Console.Write("Содержимое стека: ");
                while (stack.Count > 0)
                {
                    Console.Write($"{stack.Pop()} ");
                }

                Console.WriteLine($"\nНовая размерность стека: {stack.Count}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Произошла ошибка: {ex.Message}");
            }
            Console.ReadLine();
        }
    }
}
