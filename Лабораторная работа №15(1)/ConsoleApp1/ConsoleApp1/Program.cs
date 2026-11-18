using System;
using System.IO;
using System.Text.Json;

namespace ConsoleApp1
{
    class Character
    {
        public string name;
        public string race;
        public string grade;
        public int level;
        public string guild;
    }
    internal class Program
    {
        static Character[] characters = new Character[51];
        static int count = 0;
        static void ShowCharacters()
        {
            Console.WriteLine("Имя Раса Класс Уровень Гильдия");
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine(
                    characters[i].name
                    + characters[i].race
                    + characters[i].grade
                    + characters[i].level
                    + characters[i].guild);
            }
        }
        static void LoadCSV(string filename)
        {
            using (StreamReader reader = new StreamReader(filename))
            {
                string line = reader.ReadLine();
                count = 0;
                while ((line = reader.ReadLine()) != null && count < characters.Length)
                {
                    string[] data = ParseCSV(line);
                    if (data.Length >= 5)
                    {
                        int level;
                        if (int.TryParse(data[3], out level))
                        {
                            Character charac = new Character();
                            charac.name = data[0];
                            charac.race = data[1];
                            charac.grade = data[2];
                            charac.level = level;
                            charac.guild = data[3];
                            characters[count] = charac;
                            count++;
                        }
                    }
                }
            }
        }
        static string[] ParseCSV(string line)
        {
            string[] data = new string[0];
            string value = "";
            bool quotes = false;
            for (int i = 0; i <line.Length; i++)
            {
                char charac = line[i];
                if (charac == '"')
                {
                    if (quotes && i + 1 < line.Length && line[i = 1] == '"')
                    {
                        value += '"';
                        i++;
                    }
                    else quotes = !quotes;
                }
                else if (charac == ',' && !quotes)
                {
                    Array.Resize(ref data, data.Length + 1);
                    data[data.Length - 1] = value;
                    value = "";
                }
                else
                {
                    value += charac;
                }
            }
            Array.Resize(ref data, data.Length + 1);
            data[data.Length - 1] = value;
            return data;
        }
        static void SaveCSV()
        {
            Console.Write("Введите имя файла: ");
            string fileName = Console.ReadLine();
            using (StreamWriter writer = new StreamWriter(fileName))
            {
                writer.WriteLine("Имя Раса Класс Уровень Гильдия");
                for (int i = 0; i < count; i++)
                {
                    writer.WriteLine
                        (
                        EscapeCSV(characters[i].name)
                        + EscapeCSV(characters[i].race)
                        + EscapeCSV(characters[i].grade)
                        + characters[i].level
                        + EscapeCSV(characters[i].guild)
                        );
                }
            }
        }
        static void LoadFile()
        {
            Console.Write("Введите имя файла: ");
            string fileName = Console.ReadLine();
            if (Path.GetExtension(fileName) == ".csv")
            {
                LoadCSV(fileName);
            }
            else
            {
                Console.WriteLine("Неверный формат");
            }
        }
        static string EscapeCSV(string value)
        {
            value = value.Replace("\"", "\"\"");
            if (value.Contains(",") || value.Contains("\"") || value.Contains("\n") || value.Contains("\r"))
            {
                value = "\"" + value + "\"";
            }
            return value;
        }
        static void Main()
        {
            Console.WriteLine("Выберите действие:");
            Console.WriteLine("1. Вывести таблицу");
            Console.WriteLine("2. Загрузить файл");
            Console.WriteLine("3. Выгрузить CSV");
            Console.WriteLine("4. Выгрузить JSON");
            int choice = Convert.ToInt32(Console.ReadLine());
            if (choice == 1)
            {
                ShowCharacters();
            }
            else if (choice == 2)
            {
                LoadFile();
            }
            else if (choice == 3)
            {
                SaveCSV();
            }
            else if (choice == 4)
            {
            }
        }
    }
}