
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

            while (running)
            {
                ShowMenu();
                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1": ShowAbout(); Pause(); break;
                    case "2": ShowTimeTable(); Pause(); break;
                    case "3": ShowWorkloadTable(); Pause(); break;
                    case "0": running = false; break;
                    default: Console.WriteLine("Немає такого пункту."); Pause(); break;
                }
            }

            Console.WriteLine("До побачення.");
        }

        // Головне меню
        static void ShowMenu()
        {
            Console.WriteLine("=== Розклад занять ===");
            Console.WriteLine("1 — довідка");
            Console.WriteLine("2 — таблиця тривалості занять");
            Console.WriteLine("3 — навантаження викладачів");
            Console.WriteLine("0 — вихід");
            Console.Write("Ваш вибір: ");
        }

        // Інформація про проєкт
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

        // Введення дробового числа
        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                double number;

                if (!double.TryParse(Console.ReadLine(), out number))
                {
                    Console.WriteLine("Введіть число.");
                }
                else if (!(number >= min && number <= max))
                {
                    Console.WriteLine($"Число має бути від {min} до {max}.");
                }
                else
                {
                    return number;
                }
            }
        }

        // Введення цілого числа
        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                int number;

                if (!int.TryParse(Console.ReadLine(), out number))
                {
                    Console.WriteLine("Введіть ціле число.");
                }
                else if (number < min || number > max)
                {
                    Console.WriteLine($"Число має бути від {min} до {max}.");
                }
                else
                {
                    return number;
                }
            }
        }

        // Обчислення тривалості занять
        static double CalculateDuration(double pairs, double hours)
        {
            return pairs * hours;
        }

        // Введення кроку табулювання
        static void ShowTimeTable()
        {
            double step = ReadDouble("Введіть крок: ", 0.1, 0.5);

            PrintTimeTable(0.5, 5.0, step);
        }

        // Табулювання функції
        static void PrintTimeTable(double from, double to, double step)
        {
            Console.WriteLine($"{"Пари",10}{"Години",12}");

            for (double x = from; x <= to + 1e-9; x += step)
            {
                double y = CalculateDuration(x, 2);
                Console.WriteLine($"{x,10:F2}{y,12:F2}");
            }
        }

        // Обчислення умовного навантаження
        static int CalculateWorkload(int row, int col)
        {
            return ((row + col) % 3 + 1) * 2;
        }

        // Введення розмірів таблиці
        static void ShowWorkloadTable()
        {
            int rows = ReadInt("Кількість викладачів (1-100): ", 1, 100);
            int cols = ReadInt("Кількість днів (1-7): ", 1, 7);

            PrintWorkloadTable(rows, cols);
        }

        // Побудова таблиці навантаження
        static void PrintWorkloadTable(int rows, int cols)
        {
            int total = 0;

            Console.WriteLine("\nУмовне навантаження в академічних годинах");
            Console.Write($"{"Викладач",12}");

            for (int col = 1; col <= cols; col++)
                Console.Write($"{"День " + col,9}");

            Console.WriteLine($"{"Разом",9}");

            for (int row = 1; row <= rows; row++)
            {
                int rowSum = 0;
                Console.Write($"{row,12}");

                for (int col = 1; col <= cols; col++)
                {
                    int hours = CalculateWorkload(row, col);
                    Console.Write($"{hours,9}");
                    rowSum += hours;
                }

                Console.WriteLine($"{rowSum,9}");
                total += rowSum;
            }

            Console.Write($"{"Разом",12}");

            for (int col = 1; col <= cols; col++)
            {
                int colSum = 0;

                for (int row = 1; row <= rows; row++)
                    colSum += CalculateWorkload(row, col);

                Console.Write($"{colSum,9}");
            }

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
