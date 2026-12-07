using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace LabWork15

{
    class Character
    {
        public string name { get; set; }
        public string race { get; set; }
        public string grade { get; set; }
        public int level { get; set; }
        public string guild { get; set; }
    }

    internal class Program
    {
        static Character[] characters = new Character[1000];
        static int count = 0;

               static void ShowCharacters()
        {
            if (count == 0)
            {
                Console.WriteLine("Список пуст. Сначала загрузите файл.");
                return;
            }

            Console.WriteLine($"{"Имя",15} | {"Раса",15} | {"Класс",15} | {"Уровень",15} | {"Гильдия",15}");
            Console.WriteLine(new string('-', 87));

            for (int i = 0; i < count; i++)
            {
                Character c = characters[i];
                Console.WriteLine($"{c.name,15} | {c.race,15} | {c.grade,15} | {c.level,15} | {c.guild,15}");
            }
            Console.WriteLine($"\nВсего записей: {count}");
        }

        static string[] ParseCSV(string line)
        {
            List<string> data = new List<string>();
            string value = "";
            bool quotes = false;

            for (int i = 0; i < line.Length; i++)
            {
                char charac = line[i];
                if (charac == '"')
                {
                    if (quotes && i + 1 < line.Length && line[i + 1] == '"')
                    {
                        value += '"';
                        i++;
                    }
                    else
                    {
                        quotes = !quotes;
                    }
                }
                else if (charac == ',' && !quotes)
                {
                    data.Add(value);
                    value = "";
                }
                else
                {
                    value += charac;
                }
            }
            data.Add(value);
            return data.ToArray();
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
                        Character charac = new Character();
                        charac.name = data[0];
                        charac.race = data[1];
                        charac.grade = data[2];

                        // Твой безопасный парсинг
                        if (int.TryParse(data[3], out int level))
                        {
                            charac.level = level;
                        }

                        charac.guild = data[4];
                        characters[count] = charac;
                        count++;
                    }
                }
            }
            Console.WriteLine($"Успешно загружено {count} записей из CSV.");
        }

        static void LoadFile()
        {
            Console.Write("Введите имя путь файла: ");
            string fileName = Console.ReadLine();

            if (!File.Exists(fileName))
            {
                Console.WriteLine("Файл не найден!");
                return;
            }

            if (Path.GetExtension(fileName).ToLower() == ".csv")
            {
                LoadCSV(fileName);
            }
            else if (Path.GetExtension(fileName).ToLower() == ".json")
            {
                string json = File.ReadAllText(fileName);
                Character[] loaded = JsonSerializer.Deserialize<Character[]>(json);
                count = 0;
                foreach (var c in loaded)
                {
                    if (count < characters.Length) { characters[count] = c; count++; }
                }
                Console.WriteLine($"Успешно загружено {count} записей");
            }
            else
            {
                Console.WriteLine("Неверный формат. Нужен .csv или .json");
            }
        }

        static void SaveCSV()
        {
            if (count == 0) { Console.WriteLine("Нечего сохранять."); return; }

            Console.Write("Введите имя файла для сохранения: ");
            string fileName = Console.ReadLine();

            using (StreamWriter writer = new StreamWriter(fileName))
            {
                writer.WriteLine("Имя,Раса,Класс,Уровень,Гильдия");
                for (int i = 0; i < count; i++)
                {
                    Character c = characters[i];
                    string line = c.name + "," + c.race + "," + c.grade + "," + c.level + "," + c.guild;
                    writer.WriteLine(line);
                }
            }
            Console.WriteLine("Данные сохранены в CSV");
        }

        static void SaveJSON()
        {
            if (count == 0) { Console.WriteLine("Нечего сохранять."); return; }

            Console.Write("Введите имя файла для сохранения JSON: ");
            string fileName = Console.ReadLine();

            Character[] toSave = new Character[count];
            Array.Copy(characters, toSave, count);

            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(toSave, options);

            File.WriteAllText(fileName, json);
            Console.WriteLine("Данные сохранены в JSON");
        }

        static void Main()
        {
            while (true)
            {
                Console.WriteLine("\nВыберите действие:");
                Console.WriteLine("1. Вывести таблицу");
                Console.WriteLine("2. Загрузить файл");
                Console.WriteLine("3. Выгрузить CSV");
                Console.WriteLine("4. Выгрузить JSON");
                Console.WriteLine("0. Выход");
                Console.Write("Выберите: ");

                string input = Console.ReadLine();

                if (input == "1") ShowCharacters();
                else if (input == "2") LoadFile();
                else if (input == "3") SaveCSV();
                else if (input == "4") SaveJSON();
                else if (input == "0") break;
                else Console.WriteLine("Нет такого пункта.");

                Console.WriteLine("\nНажмите клавишу чтобы продолжить");
                Console.ReadKey();
            }
        }
    }
}
