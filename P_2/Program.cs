using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string fileName = "C:\\Users\\232416\\Documents\\Дневник.txt";
            Console.WriteLine("ДНЕВНИК НАСТРОЕНИЙ");

            DateTime now = DateTime.Now;
            Console.WriteLine("Дневник настроений");
            Console.WriteLine(now.ToString("MM.dd.yyyy День недели: dddd"));
            Console.Write($"Оцените свое моральное состояние(1-5) ");
            int n = int.Parse(Console.ReadLine());
            Console.Write($"Введите краткий комментарий: ");
            string k = Console.ReadLine();
            using (StreamWriter sw = new StreamWriter(fileName, true))
            {
                sw.WriteLine($"[{now.ToString("MM.dd.yyyy День недели: dddd")}] Настроение: {n}/5 - {k}");
                Console.WriteLine($"Запись добалена");
            }
            int a = 0;
            using (StreamReader sr = new StreamReader(fileName))
            {
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    a++;
                }
            }
            List<string> mas = new List<string>();
            using (StreamReader sr = new StreamReader(fileName))
            {
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    mas.Add(line);
                }
            }
            int b = 1;
            for (int i = mas.Count; i > mas.Count - 3; i--)
            {
                Console.WriteLine($"{i}. {mas[i - 1]}");
            }
            mas.Clear();
        }
    }
}
