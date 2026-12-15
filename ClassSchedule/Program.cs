
using System;
using System.Text;

namespace ClassSchedule
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            double[] values = new double[100];
            int count = 0;
            bool running = true;

            while (running)
            {
                ShowMenu();
                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        ShowAbout();
                        Pause();
                        break;

                    case "2":
                        double step = ReadDouble("Введіть крок: ", 0.1, 0.5);
                        PrintTimeTable(0.5, 5.0, step);
                        Pause();
                        break;

                    case "3":
                        int rows = ReadInt("Кількість викладачів: ", 1, 100);
                        int cols = ReadInt("Кількість днів: ", 1, 7);
                        PrintWorkloadTable(rows, cols);
                        Pause();
                        break;

                    case "4":
                        double value = ReadDouble("Введіть кількість годин: ", 0, 168);
                        AddValue(values, ref count, value);
                        Console.WriteLine($"Кількість значень: {count}");
                        Pause();
                        break;

                    case "5":
                        PrintValues(values, count);
                        Pause();
                        break;

                    case "6":
                        ShowStatistics(values, count);
                        Pause();
                        break;

                    case "7":
                        ShowExperiment();
                        Pause();
                        break;

                    case "8":
                        PrintValues(values, count);

                        if (count > 0)
                        {
                            int number = ReadInt("Номер для видалення: ",
                                int.MinValue, int.MaxValue);

                            RemoveAt(values, ref count, number);
                            PrintValues(values, count);
                        }

                        Pause();
                        break;

                    case "0":
                        running = false;
                        break;

                    default:
                        Console.WriteLine("Немає такого пункту.");
                        Pause();
                        break;
                }
            }

            Console.WriteLine("До побачення.");
        }

        static void ShowMenu()
        {
            Console.WriteLine("=== Розклад занять ===");
            Console.WriteLine("1 — довідка");
            Console.WriteLine("2 — таблиця тривалості занять");
            Console.WriteLine("3 — навантаження викладачів");
            Console.WriteLine("4 — додати значення");
            Console.WriteLine("5 — показати значення");
            Console.WriteLine("6 — показати статистику");
            Console.WriteLine("7 — дослід з параметрами");
            Console.WriteLine("8 — видалити за номером");
            Console.WriteLine("0 — вихід");
            Console.Write("Ваш вибір: ");
        }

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
                    Console.WriteLine("Введіть число.");
                else if (!(number >= min && number <= max))
                    Console.WriteLine($"Число має бути від {min} до {max}.");
                else
                    return number;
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
                    Console.WriteLine("Введіть ціле число.");
                else if (number < min || number > max)
                    Console.WriteLine($"Число має бути від {min} до {max}.");
                else
                    return number;
            }
        }

        static double CalculateDuration(double pairs, double hours)
        {
            return pairs * hours;
        }

        static void PrintTimeTable(double from, double to, double step)
        {
            Console.WriteLine($"{"Пари",10}{"Години",12}");

            for (double x = from; x <= to + 1e-9; x += step)
            {
                double y = CalculateDuration(x, 2);
                Console.WriteLine($"{x,10:F2}{y,12:F2}");
            }
        }

        static int CalculateWorkload(int row, int col)
        {
            return ((row + col) % 3 + 1) * 2;
        }

        static void PrintWorkloadTable(int rows, int cols)
        {
            int total = 0;

            Console.WriteLine("Умовне навантаження в академічних годинах");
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

        // Додавання значення до масиву
        static void AddValue(double[] values, ref int count, double value)
        {
            if (count == values.Length)
            {
                Console.WriteLine("Масив заповнений.");
                return;
            }

            values[count] = value;
            count++;

            Console.WriteLine("Значення додано.");
        }

        // Виведення заповнених елементів
        static void PrintValues(double[] values, int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Масив порожній.");
                return;
            }

            Console.WriteLine($"{"Номер",8}{"Години",12}");

            for (int i = 0; i < count; i++)
                Console.WriteLine($"{i + 1,8}{values[i],12:F2}");
        }

        // Пошук найбільшого значення та його номера
        static void FindMax(double[] values, int count,
            out double max, out int number)
        {
            max = 0;
            number = 0;

            if (count == 0)
                return;

            max = values[0];
            number = 1;

            for (int i = 1; i < count; i++)
            {
                if (values[i] > max)
                {
                    max = values[i];
                    number = i + 1;
                }
            }
        }

        // Виведення статистики
        static void ShowStatistics(double[] values, int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Масив порожній.");
                return;
            }

            FindMax(values, count, out double max, out int number);

            Console.WriteLine($"Кількість значень: {count}");
            Console.WriteLine($"Найбільше значення: {max:F2}");
            Console.WriteLine($"Номер значення: {number}");
        }

        // Зміна копії числа
        static void ChangeNumber(int number)
        {
            number = number + 10;
        }

        // Зміна елемента масиву
        static void ChangeArray(int[] numbers)
        {
            numbers[0] = numbers[0] + 10;
        }

        // Дослід з параметрами
        static void ShowExperiment()
        {
            int number = 5;
            int[] numbers = { 5 };

            Console.WriteLine($"Число до виклику: {number}");
            ChangeNumber(number);
            Console.WriteLine($"Число після виклику: {number}");

            Console.WriteLine($"Масив до виклику: {numbers[0]}");
            ChangeArray(numbers);
            Console.WriteLine($"Масив після виклику: {numbers[0]}");
        }

        // Видалення значення за номером
        static void RemoveAt(double[] values, ref int count, int index)
        {
            if (index < 1 || index > count)
            {
                Console.WriteLine("Неправильний номер.");
                return;
            }

            for (int i = index - 1; i < count - 1; i++)
            {
                values[i] = values[i + 1];
            }

            count--;
            values[count] = 0;

            Console.WriteLine("Значення видалено.");
        }

        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey(true);
            Console.Clear();
        }
    }
}
