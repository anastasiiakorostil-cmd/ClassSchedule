
using System;
using System.Text;

namespace ClassSchedule
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            bool running = true;

            // Головне меню
            while (running)
            {
                Console.WriteLine("=== Розклад занять ===");
                Console.WriteLine("1 — довідка");
                Console.WriteLine("2 — таблиця тривалості занять");
                Console.WriteLine("3 — навантаження викладачів");
                Console.WriteLine("0 — вихід");
                Console.Write("Ваш вибір: ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        ShowAbout();
                        Pause();
                        break;

                    case "2":
                        Console.WriteLine("Поки не зроблено.");
                        Pause();
                        break;

                    case "3":
                        Console.WriteLine("Поки не зроблено.");
                        Pause();
                        break;

                    case "0":
                        running = false;
                        Console.WriteLine("До побачення.");
                        break;

                    default:
                        Console.WriteLine("Немає такого пункту.");
                        Pause();
                        break;
                }
            }
        }

        // Довідка про програму
        static void ShowAbout()
        {
            Console.WriteLine("Тема 11. Розклад занять");
            Console.WriteLine("Сутність: пара");
            Console.WriteLine("Код — int");
            Console.WriteLine("Дисципліна — string");
            Console.WriteLine("Викладач — string");
            Console.WriteLine("Група — string");
            Console.WriteLine("День тижня — string");
            Console.WriteLine("Номер пари — int");
            Console.WriteLine("Аудиторія — string");
            Console.WriteLine("Код типу заняття — int");
        }

        // Пауза та очищення екрана
        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey(true);
            Console.Clear();
        }
    }
}

