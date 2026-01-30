using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Threading.Tasks;

namespace Practic_2
{
    class Program
    {
        static void Main(string[] args)
        {
            string fileName = "Моя_биография.txt";
            using (StreamWriter writer = new StreamWriter(fileName))
            {
                writer.WriteLine("- Меня зовут Рустем");
                writer.WriteLine("- Мне 18 лет");
                writer.WriteLine("-  Я учусь программированию");
                writer.WriteLine("-  Мое хобби");
                writer.WriteLine("- Мечтаю стать разработчиком");
            }
            Console.WriteLine("Файл создан. Исходное содержимое:");

            // Показываем исходный файл
            using (StreamReader reader = new StreamReader(fileName))
            {
                int lines = 0;
                string line;

                while ((line = reader.ReadLine()) != null)
                {
                    Console.WriteLine($"{ lines} {line.Substring(2)}");
                    lines++;
                }
                Console.WriteLine("Всего строк" + lines);
            }





        }
    }
}
