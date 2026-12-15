using System;
using System.Text;

namespace ClassSchedule
{
    internal class Program
    {
        // Місткість сховища
        const int Capacity = 100;

        // Паралельні масиви
        static int[] ids = new int[Capacity];
        static string[] subjects = new string[Capacity];
        static string[] teachers = new string[Capacity];
        static string[] groups = new string[Capacity];
        static string[] days = new string[Capacity];
        static int[] numbers = new int[Capacity];
        static string[] rooms = new string[Capacity];
        static int[] typeIds = new int[Capacity];

        // Кількість записів та наступний код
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
                    case "1": ShowLessons(); Pause(); break;
                    case "2": AddLesson(); Pause(); break;
                    case "3": FillExamples(); Pause(); break;
                    case "0": running = false; break;
                    default:
                        Console.WriteLine("Немає такого пункту.");
                        Pause();
                        break;
                }
            }
        }

        // Головне меню
        static void ShowMenu()
        {
            Console.WriteLine("=== Розклад занять ===");
            Console.WriteLine("1 — показати всі записи");
            Console.WriteLine("2 — додати запис");
            Console.WriteLine("3 — заповнити готовими записами");
            Console.WriteLine("0 — вихід");
            Console.Write("Ваш вибір: ");
        }

        // Введення непорожнього рядка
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

        // Введення цілого числа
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

        // Перевірка дня тижня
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

        // Додавання запису з клавіатури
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

            SaveLesson(subject, teacher, group, day,
                number, room, typeId);

            Console.WriteLine($"Додано запис №{ids[count - 1]}.");
        }

        // Збереження полів у масиви
        static void SaveLesson(string subject, string teacher,
            string group, string day, int number,
            string room, int typeId)
        {
            if (count == Capacity)
                return;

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
        }

        // Виведення всіх записів
        static void ShowLessons()
        {
            if (count == 0)
            {
                Console.WriteLine("Записів поки немає.");
                return;
            }

            Console.WriteLine(
                $"{"Код",4} {"Дисципліна",-18} {"Викладач",-14} " +
                $"{"Група",-8} {"День",-12} {"Пара",5} " +
                $"{"Ауд.",7} {"Тип",5}");

            for (int i = 0; i < count; i++)
            {
                Console.WriteLine(
                    $"{ids[i],4} {subjects[i],-18} {teachers[i],-14} " +
                    $"{groups[i],-8} {days[i],-12} {numbers[i],5} " +
                    $"{rooms[i],7} {typeIds[i],5}");
            }

            Console.WriteLine($"\nЗаписів: {count}");

            ShowWorkload();
        }

        // Обчислення годин одного викладача
        static int CalculateWorkload(string[] teachers,
            int count, string teacher)
        {
            int hours = 0;

            for (int i = 0; i < count; i++)
            {
                if (teachers[i].ToLower() == teacher.ToLower())
                    hours += 2;
            }

            return hours;
        }

        // Виведення тижневого навантаження
        static void ShowWorkload()
        {
            Console.WriteLine("\nНавантаження за тиждень:");
            Console.WriteLine($"{"Викладач",-18} {"Години",8}");

            for (int i = 0; i < count; i++)
            {
                bool repeated = false;

                for (int j = 0; j < i; j++)
                {
                    if (teachers[j].ToLower() ==
                        teachers[i].ToLower())
                        repeated = true;
                }

                if (!repeated)
                {
                    int hours = CalculateWorkload(
                        teachers, count, teachers[i]);

                    Console.WriteLine(
                        $"{teachers[i],-18} {hours,8}");
                }
            }
        }

        // Заповнення готовими записами
        static void FillExamples()
        {
            if (Capacity - count < 6)
            {
                Console.WriteLine("Недостатньо вільного місця.");
                return;
            }

            SaveLesson("Математика", "Коваль", "КН-21",
                "понеділок", 1, "201", 1);

            SaveLesson("Інформатика", "Бондар", "КН-21",
                "понеділок", 2, "205", 2);

            SaveLesson("Англійська", "Мельник", "КН-21",
                "вівторок", 1, "103", 2);

            SaveLesson("Математика", "Коваль", "КН-22",
                "середа", 2, "201", 2);

            SaveLesson("Інформатика", "Бондар", "КН-22",
                "четвер", 3, "205", 3);

            SaveLesson("Англійська", "Мельник", "КН-22",
                "п'ятниця", 1, "103", 1);

            Console.WriteLine("Додано 6 готових записів.");
        }

        static void Pause()
        {
            Console.WriteLine("Натисніть будь-яку клавішу...");
            Console.ReadKey(true);
            Console.Clear();
        }
    }
}