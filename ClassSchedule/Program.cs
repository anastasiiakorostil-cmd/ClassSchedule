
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
                        ShowTimeTable();
                        Pause();
                        break;

                    case "3":
                        ShowWorkloadTable();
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

        // Таблиця тривалості занять
        static void ShowTimeTable()
        {
            double from = 0.5;
            double to = 5.0;

            Console.Write("Введіть крок: ");
            double step;

            if (!double.TryParse(Console.ReadLine(), out step)
                || !(step >= 0.1 && step <= 0.5))
            {
                Console.WriteLine("Неправильний крок.");
                return;
            }

            Console.WriteLine($"{"Пари",10}{"Години",12}");

            for (double x = from; x <= to + 1e-9; x += step)
            {
                double y = x * 2;
                Console.WriteLine($"{x,10:F2}{y,12:F2}");
            }
        }

        // Таблиця навантаження викладачів
        static void ShowWorkloadTable()
        {
            int rows;
            int cols;

            Console.Write("Кількість викладачів (1-100): ");

            if (!int.TryParse(Console.ReadLine(), out rows)
                || rows <= 0 || rows > 100)
            {
                Console.WriteLine("Неправильна кількість викладачів.");
                return;
            }

            Console.Write("Кількість днів (1-7): ");

            if (!int.TryParse(Console.ReadLine(), out cols)
                || cols <= 0 || cols > 7)
            {
                Console.WriteLine("Неправильна кількість днів.");
                return;
            }

            int total = 0;

            Console.WriteLine("\nУмовне навантаження в академічних годинах");

            // Заголовок таблиці
            Console.Write($"{"Викладач",12}");

            for (int col = 1; col <= cols; col++)
            {
                Console.Write($"{"День " + col,9}");
            }

            Console.WriteLine($"{"Разом",9}");

            // Рядки та стовпці таблиці
            for (int row = 1; row <= rows; row++)
            {
                int rowSum = 0;

                Console.Write($"{row,12}");

                for (int col = 1; col <= cols; col++)
                {
                    int hours = ((row + col) % 3 + 1) * 2;

                    Console.Write($"{hours,9}");

                    rowSum += hours;
                }

                Console.WriteLine($"{rowSum,9}");

                total += rowSum;
            }

            // Підсумки стовпців
            Console.Write($"{"Разом",12}");

            for (int col = 1; col <= cols; col++)
            {
                int colSum = 0;

                for (int row = 1; row <= rows; row++)
                {
                    int hours = ((row + col) % 3 + 1) * 2;

                    colSum += hours;
                }

                Console.Write($"{colSum,9}");
            }

            // Загальний підсумок
            Console.WriteLine($"{total,9}");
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
