using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string fileName = "C:\\Users\\232416\\Desktop\\Practic_2\\bin\\Debug\\ПокупкиВМагазине.txt";
            string fileName1 = "C:\\Users\\232416\\Desktop\\Practic_2\\bin\\Debug\\ПокупкиВМагазине1.txt";
            if (!File.Exists(fileName))
            {
                using (StreamWriter writer = new StreamWriter(fileName))
                {
                }
                Console.WriteLine("Файл создан");
            }
            int a = 0;
            while (a != 5)
            {
                Console.Clear();
                Console.WriteLine($"=== МЕНЮ СПИСКА ПОКУПОК ===");
                Console.WriteLine($"1. Показать список покупок");
                Console.WriteLine($"2. Добавить покупку");
                Console.WriteLine($"3. Отметить покупку выполненной");
                Console.WriteLine($"4. Очистить список");
                Console.WriteLine($"5. Выход");
                Console.Write($"\nВыберите действие (1-5): ");

                a = int.Parse(Console.ReadLine());
                Console.WriteLine();
                switch (a)
                {
                    case 1:
                        using (StreamReader br = new StreamReader(fileName))
                        {
                            Console.WriteLine(br.ReadToEnd());
                        }
                        break;
                    case 2:
                        using (StreamWriter nr = new StreamWriter(fileName, true))
                        {
                            nr.WriteLine($"[]{Console.ReadLine()}");
                        }
                        break;
                    case 3:
                        List<string> list = new List<string>();
                        using (StreamReader sr = new StreamReader(fileName))
                        {
                            string line;
                            while ((line = sr.ReadLine()) != null)
                            {
                                list.Add(line);
                            }
                        }
                        Console.WriteLine($"Введите совершенную покупку");
                        string p = Console.ReadLine();
                        using (StreamReader s = new StreamReader(fileName))
                        using (StreamWriter w = new StreamWriter(fileName))
                        {
                            string line;
                            while ((line = s.ReadLine()) != null)
                            {
                                string[] e = line.Split(' ');
                                if (e[1].StartsWith(p))
                                {
                                    line = $"[x] {e[1]}";
                                    Console.WriteLine($"Покупка отмечена");
                                }
                                w.WriteLine(line);
                            }
                        }
                        File.Delete(fileName);
                        File.Move(fileName1, fileName);
                        Console.WriteLine($"Список обновлен");
                        using (StreamReader sr = new StreamReader(fileName))
                        {
                            Console.WriteLine(sr.ReadToEnd());
                        }
                        Console.WriteLine("_________________");
                        break;
                    case 4:
                        using (StreamReader s = new StreamReader(fileName))
                        using (StreamWriter w = new StreamWriter(fileName1))
                        {
                            string line = s.ReadToEnd();
                            line = "";
                            w.WriteLine(line);
                        }
                        File.Delete(fileName);
                        File.Move(fileName1, fileName);
                        Console.WriteLine($"Список очищен");
                        Console.WriteLine("_________________");
                        break;
                    case 5:
                        Console.WriteLine("Выход из программы.");
                        break;
                    default:
                        Console.WriteLine("Неверный выбор. Введите число от 1 до 5.");
                        break;
                }
            }
            Console.WriteLine("_________________");
        }
    }
}