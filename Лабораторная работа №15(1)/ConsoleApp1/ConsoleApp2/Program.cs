using System;
using System.IO;
namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите имя файла: ");
            string fileName = Console.ReadLine();
            using (StreamReader reader = new StreamReader(fileName))
            {
                string line;
                int count = 0;
                if (!File.Exists(fileName))
                {
                    Console.WriteLine("Файла не существует");
                }
                while ((line = reader.ReadLine()) != null)
                {
                    string[] data = line.Split(',');
                    for (int i = 0; i < data.Length; i++)
                    {
                        Console.Write(data[i]);
                    }
                    Console.WriteLine();
                    count++;
                }
            }
        }
    }
}
