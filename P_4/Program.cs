using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace n6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string fileName = "C:\\Users\\232416\\Desktop\\Practic_2\\bin\\Debug\\Задание6.txt";

            using (StreamWriter writer = new StreamWriter(fileName))
            {
                writer.WriteLine(Console.ReadLine());
            }

            string fileName1 = "C:\\Users\\232416\\Desktop\\Practic_2\\bin\\Debug\\Задание61.txt";
            using (StreamReader reader = new StreamReader(fileName))
            using (StreamWriter writer = new StreamWriter(fileName1))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    char[] chars = line.ToCharArray();

                    for (int i = 0; i < chars.Length; i++)
                    {
                        if (chars[i] == 'z') chars[i] = 'a';
                        else if (chars[i] == 'Z') chars[i] = 'A';
                        else if (chars[i] == '9') chars[i] = '0';
                        else if (chars[i] >= 'a' && chars[i] < 'z'
                                 chars[i] >= 'A' && chars[i] < 'Z'
                                 chars[i] >= '0' && chars[i] < '9')
                        {
                        chars[i] = (char)(chars[i] + 1);
                    }
                }

                string newLine = new string(chars);
                writer.WriteLine(newLine);
            }
            using (StreamReader reader = new StreamReader(fileName1))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    Console.Write(line);
                }
            }
        }
    }
}
        