using System;
using System.Text;
namespace ClassSchedule
{
    class Program
    {
        const int Capacity = 100;
        static int[] ids = new int[Capacity], numbers = new int[Capacity], typeIds = new int[Capacity];
        static string[] subjects = new string[Capacity], teachers = new string[Capacity], groups = new string[Capacity], days = new string[Capacity], rooms = new string[Capacity];
        static int count = 0, nextId = 1;
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            while (true)
            {
                Console.WriteLine("1 — записи; 2 — додати; 3 — пошук;  9 — приклади; 0 — вихід");
                switch (Console.ReadLine())
                {
                    case "1": ShowLessons(); break;
                    case "2": AddLesson(); break;
                    case "3": Search(); break;

                    case "9": FillExamples(); break;
                    case "0": return;
                    default: Console.WriteLine("Немає такого пункту."); break;
                }
                Console.WriteLine("Натисніть будь-яку клавішу...");
                Console.ReadKey(true); Console.Clear();
            }
        }
        static string ReadText(string prompt)
        {
            while (true) { Console.Write(prompt); string s = Console.ReadLine().Trim(); if (s != "") return s; }
        }
        static int ReadInt(string prompt, int min, int max)
        {
            while (true) { Console.Write(prompt); int n; if (int.TryParse(Console.ReadLine(), out n) && n >= min && n <= max) return n; Console.WriteLine("Неправильне число."); }
        }
        static bool ValidDay(string s)
        {
            return s == "понеділок" || s == "вівторок" || s == "середа" || s == "четвер" || s == "п'ятниця" || s == "субота" || s == "неділя";
        }
        static string ReadDay()
        {
            while (true) { string s = ReadText("День: ").ToLower(); if (ValidDay(s)) return s; Console.WriteLine("Неправильний день."); }
        }
        static void SaveLesson(string subject, string teacher, string group, string day, int number, string room, int type)
        {
            ids[count] = nextId++; subjects[count] = subject; teachers[count] = teacher; groups[count] = group; days[count] = day; numbers[count] = number; rooms[count] = room; typeIds[count] = type; count++;
        }
        static void AddLesson()
        {
            if (count == Capacity) { Console.WriteLine("Сховище заповнене."); return; }
            SaveLesson(ReadText("Дисципліна: "), ReadText("Викладач: "), ReadText("Група: "), ReadDay(), ReadInt("Пара: ", 1, 8), ReadText("Аудиторія: "), ReadInt("Тип: ", 1, 3));
            Console.WriteLine("Запис додано.");
        }
        static void Header() { Console.WriteLine("Код  Дисципліна        Викладач     Група    День         Пара Ауд. Тип"); }
        static void PrintRow(int i)
        {
            Console.WriteLine($"{ids[i],3}  {subjects[i],-17} {teachers[i],-12} {groups[i],-8} {days[i],-12} {numbers[i],4} {rooms[i],4} {typeIds[i],3}");
        }
        static void ShowLessons()
        {
            if (count == 0) { Console.WriteLine("Сховище порожнє."); return; }
            Header(); for (int i = 0; i < count; i++) PrintRow(i);
        }
        static void FillExamples()
        {
            if (Capacity - count < 6) { Console.WriteLine("Недостатньо місця."); return; }
            SaveLesson("Математика", "Коваль", "КН-21", "понеділок", 1, "201", 1);
            SaveLesson("Інформатика", "Бондар", "КН-21", "понеділок", 2, "205", 2);
            SaveLesson("Англійська", "Мельник", "КН-21", "вівторок", 1, "103", 2);
            SaveLesson("Математика", "Коваль", "КН-22", "середа", 2, "201", 2);
            SaveLesson("Інформатика", "Бондар", "КН-22", "четвер", 3, "205", 3);
            SaveLesson("Англійська", "Мельник", "КН-22", "п'ятниця", 1, "103", 1);
            Console.WriteLine("Додано 6 записів.");
        }
        // Лінійний пошук за кодом
        static int FindById(int id)
        {
            for (int i = 0; i < count; i++) if (ids[i] == id) return i;
            return -1;
        }
        // Пошук за текстом або діапазоном
        static void Search()
        {
            int mode = ReadInt("1 — дисципліна; 2 — діапазон пар: ", 1, 2);
            string query = ""; int from = 0, to = 0;
            if (mode == 1) query = ReadText("Частина назви: ");
            else
            {
                from = ReadInt("Від: ", 1, 8); to = ReadInt("До: ", 1, 8);
                if (from > to) { Console.WriteLine("Нижня межа більша за верхню."); return; }
            }
            int found = 0;
            for (int i = 0; i < count; i++)
            {
                if ((mode == 1 && subjects[i].Contains(query)) || (mode == 2 && numbers[i] >= from && numbers[i] <= to))
                { if (found == 0) Header(); PrintRow(i); found++; }
            }
            if (found == 0) Console.WriteLine("Нічого не знайдено.");
            else Console.WriteLine($"Знайдено: {found}");
        }
    }
}
