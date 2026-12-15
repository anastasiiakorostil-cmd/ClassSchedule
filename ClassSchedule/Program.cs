using System;
using System.Text;

namespace ClassSchedule
{
    internal class Program
    {
        const int Capacity = 100;

        static int[] ids = new int[Capacity];
        static string[] subjects = new string[Capacity];
        static string[] teachers = new string[Capacity];
        static string[] groups = new string[Capacity];
        static string[] days = new string[Capacity];
        static int[] numbers = new int[Capacity];
        static string[] rooms = new string[Capacity];
        static int[] typeIds = new int[Capacity];

        static int count = 0;
        static int nextId = 1;

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            bool running = true;

            while (running)
            {
                ShowMenu();

                switch (Console.ReadLine())
                {
                    case "2": AddLesson(); Pause(); break;
                    case "0": running = false; break;
                    default:
                        Console.WriteLine("Немає такого пункту.");
                        Pause();
                        break;
                }
            }
        }

        static void ShowMenu()
        {
            Console.WriteLine("=== Розклад занять ===");
            Console.WriteLine("2 — додати запис");
            Console.WriteLine("0 — вихід");
            Console.Write("Ваш вибір: ");
        }

        static string ReadText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = Console.ReadLine().Trim();

                if (text != "")
                    return text;

                Console.WriteLine("Поле не може бути порожнім.");
            }
        }

        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);

                if (int.TryParse(Console.ReadLine(), out int value)
                    && value >= min && value <= max)
                    return value;

                Console.WriteLine($"Введіть число від {min} до {max}.");
            }
        }

        static string ReadDay()
        {
            while (true)
            {
                string day = ReadText("День тижня: ").ToLower();

                if (day == "понеділок" || day == "вівторок"
                    || day == "середа" || day == "четвер"
                    || day == "п'ятниця" || day == "субота"
                    || day == "неділя")
                    return day;

                Console.WriteLine("Неправильний день тижня.");
            }
        }

        static void AddLesson()
        {
            if (count == Capacity)
            {
                Console.WriteLine("Сховище заповнене.");
                return;
            }

            string subject = ReadText("Дисципліна: ");
            string teacher = ReadText("Викладач: ");
            string group = ReadText("Група: ");
            string day = ReadDay();
            int number = ReadInt("Номер пари: ", 1, 8);
            string room = ReadText("Аудиторія: ");
            int typeId = ReadInt("Код типу заняття: ", 1, 3);

            ids[count] = nextId;
            subjects[count] = subject;
            teachers[count] = teacher;
            groups[count] = group;
            days[count] = day;
            numbers[count] = number;
            rooms[count] = room;
            typeIds[count] = typeId;

            count++;
            nextId++;

            Console.WriteLine($"Додано запис №{ids[count - 1]}.");
        }

        static void Pause()
        {
            Console.WriteLine("Натисніть будь-яку клавішу...");
            Console.ReadKey(true);
            Console.Clear();
        }
    }
}