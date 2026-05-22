using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Control_Work
{
    internal class Program
    {
        static string filePath = "quests.txt";

        static async Task Main(string[] args)
        {
            Console.WriteLine("=== СИСТЕМА КВЕСТОВ ===");
            Console.WriteLine();

            var storage = new Storage<Quest>();

            storage.ItemAdded += (quest) => Console.WriteLine($"Загружен квест: {quest}");

            storage.ItemSelected += (quest) => Console.WriteLine($"Выбран квест: {quest}");

            await LoadQuestAsync(filePath, storage);

            Console.WriteLine("Создана ленивая выборка активных квестов.");
            var activeFilter = new ActiveQuestFilter();
            var activeQuests = storage.FilterLazy(activeFilter);
            Console.WriteLine("До перебора квесты ещё не выбраны.\n");

            Console.WriteLine("Начинаем перебор активных квестов:");
            foreach (var quest in activeQuests)
            {
                Console.WriteLine($"Активный квест: {quest}");
            }

            Console.WriteLine();
            Console.WriteLine("Дорогие квесты (награда >= 200):");
            var expensiveFilter = new ExpensiveQuestFilter();
            var expensiveQuests = storage.FilterLazy(expensiveFilter);

            foreach (var quest in expensiveQuests)
            {
                Console.WriteLine($"Дорогой квест: {quest}");
            }

            Console.WriteLine("\nПрограмма завершила работу.");
        }

        static async Task LoadQuestAsync(string filepath, Storage<Quest> storage)
        {
            Console.WriteLine("Загрузка квестов из файла quests.txt...");

            if (File.Exists(filepath))
            {
                string[] lines = File.ReadAllLines(filepath);

                foreach (string line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    string[] parts = line.Split(';');

                    if (parts.Length == 3)
                    {
                        string title = parts[0].Trim();
                        string status = parts[1].Trim();
                        if (int.TryParse(parts[2].Trim(), out int reward))
                        {
                            Quest quest = new Quest(title, status, reward);
                            storage.Add(quest);
                        }
                    }
                }
            }
            else
            {
                string sampleData = "50\nCollect Herbs;Active;30\nOpen Gate;Locked;200\nSave Village;Active;300\nFind Secret Room;Completed;150\nKill Dragon;Locked;1000";
                File.WriteAllText(filepath, sampleData);
                Console.WriteLine("Файл создан с примером данных.");
            }
        }
    }
}
