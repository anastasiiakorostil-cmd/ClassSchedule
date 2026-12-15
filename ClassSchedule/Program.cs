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
        const int CatCapacity = 20;
        static int[] catIds = new int[CatCapacity];
        static string[] catNames = new string[CatCapacity];
        static bool[] catActive = new bool[CatCapacity];
        static int catCount = 0, nextCatId = 1;
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            SaveCategory("Лекція"); SaveCategory("Практична");
            SaveCategory("Лабораторна"); SaveCategory("Семінар");
            while (true)
            {
                Console.WriteLine("1 — записи; 2 — додати; 3 — пошук; 4 — змінити; 5 — видалити; 6 — зведена таблиця; 8 — підсумки; 7 — довідник; 9 — приклади; 10 — коди символів; 0 — вихід");
                switch (Console.ReadLine())
                {
                    case "1": ShowLessons(); break;
                    case "2": AddLesson(); break;
                    case "3": Search(); break;
                    case "4": EditLesson(); break;
                    case "5": DeleteLesson(); break;
                    case "6": ShowGrid(); break;
                    case "8": ShowSummary(); break;
                    case "7": CategoryMenu(); break;
                    case "9": FillExamples(); break;
                    case "10": ShowCodes(); break;
                    case "0": return;
                    default: Console.WriteLine("Немає такого пункту."); break;
                }
                Console.WriteLine("Натисніть будь-яку клавішу...");
                Console.ReadKey(true); Console.Clear();
            }
        }
        static void ShowCodes()
        {
            Console.Write("Рядок: "); string value = Console.ReadLine() ?? "";
            Console.WriteLine("Символ | Код Unicode | Байти UTF-8");
            int symbols = 0;
            for (int i = 0; i < value.Length; i++)
            {
                int length = char.IsSurrogatePair(value, i) ? 2 : 1;
                string symbol = value.Substring(i, length);
                int code = length == 2 ? char.ConvertToUtf32(value, i) : (int)value[i];
                Console.WriteLine($"{(symbol == " " ? "пробіл" : symbol)} | {code} | {Encoding.UTF8.GetByteCount(symbol)}");
                symbols++; i += length - 1;
            }
            Console.WriteLine($"Символів: {symbols}; Length: {value.Length}; байтів: {Encoding.UTF8.GetByteCount(value)}");
        }
        // Збереження позиції довідника
        static void SaveCategory(string name)
        {
            catIds[catCount] = nextCatId++;
            catNames[catCount] = name;
            catActive[catCount] = true;
            catCount++;
        }
        static int CategoryIndex(int id)
        {
            for (int i = 0; i < catCount; i++)
                if (catIds[i] == id) return i;
            return -1;
        }
        static string CategoryName(int id)
        {
            int i = CategoryIndex(id);
            return i == -1 ? "(невідома)" : catNames[i];
        }
        // Додавання унікальної назви
        static void AddCategory()
        {
            if (catCount == CatCapacity) { Console.WriteLine("Довідник заповнений."); return; }
            string name = ReadText("Назва типу: ");
            for (int i = 0; i < catCount; i++)
                if (catNames[i].ToLower() == name.ToLower())
                { Console.WriteLine("Така назва вже є."); return; }
            SaveCategory(name);
            Console.WriteLine("Тип додано.");
        }
        static void ShowCategories(bool onlyActive)
        {
            if (catCount == 0) { Console.WriteLine("Довідник порожній."); return; }
            for (int i = 0; i < catCount; i++)
                if (!onlyActive || catActive[i])
                    Console.WriteLine($"{catIds[i]} — {catNames[i]} ({(catActive[i] ? "активний" : "вимкнений")})");
        }
        static bool IsActive(int id)
        {
            int i = CategoryIndex(id);
            return i >= 0 && catActive[i];
        }
        static bool HasActive()
        {
            for (int i = 0; i < catCount; i++) if (catActive[i]) return true;
            return false;
        }
        static void DisableCategory()
        {
            ShowCategories(false);
            int i = CategoryIndex(ReadInt("Код типу: ", 1, int.MaxValue));
            if (i == -1) { Console.WriteLine("Типу немає."); return; }
            catActive[i] = false;
            Console.WriteLine("Тип вимкнено.");
        }
        static void CategoryMenu()
        {
            Console.WriteLine("1 — перегляд; 2 — додати; 3 — вимкнути");
            switch (Console.ReadLine())
            {
                case "1": ShowCategories(false); break;
                case "2": AddCategory(); break;
                case "3": DisableCategory(); break;
                default: Console.WriteLine("Немає такого пункту."); break;
            }
        }
        static int ReadCategory()
        {
            ShowCategories(true);
            while (true)
            {
                int id = ReadInt("Код типу: ", 1, int.MaxValue);
                if (IsActive(id)) return id;
                Console.WriteLine("Оберіть активний тип.");
            }
        }
        static int EditCategory(int old)
        {
            ShowCategories(true);
            while (true)
            {
                Console.Write($"Тип [{CategoryName(old)}]: ");
                string s = Normalize(Console.ReadLine());
                if (s == "") return old;
                int id;
                if (int.TryParse(s, out id) && IsActive(id)) return id;
                Console.WriteLine("Оберіть активний тип.");
            }
        }
        static string[] week = { "понеділок", "вівторок", "середа", "четвер", "п'ятниця", "субота", "неділя" };
        static string[] shortDays = { "Пн", "Вт", "Ср", "Чт", "Пт", "Сб", "Нд" };
        // Побудова сітки за типами занять і днями
        static int[,] BuildGrid(bool sumMode)
        {
            int[,] grid = new int[catCount, 7];
            for (int k = 0; k < count; k++)
            {
                int row = CategoryIndex(typeIds[k]);
                int col = -1;
                for (int j = 0; j < 7; j++)
                    if (week[j] == days[k]) col = j;
                if (row >= 0 && col >= 0)
                    grid[row, col] += sumMode ? numbers[k] : 1;
            }
            return grid;
        }
        static void ShowGrid()
        {
            if (catCount == 0 || count == 0) { Console.WriteLine("Немає даних для таблиці."); return; }
            int mode = ReadInt("1 — кількість; 2 — сума номерів пар: ", 1, 2);
            PrintGrid(BuildGrid(mode == 2));
        }
        // Виведення сітки та підсумків по краях
        static void PrintGrid(int[,] grid)
        {
            int[] colTotals = new int[grid.GetLength(1)];
            int grandTotal = 0;
            Console.Write($"{"Тип заняття",-18}");
            for (int j = 0; j < grid.GetLength(1); j++) Console.Write($"{shortDays[j],5}");
            Console.WriteLine($"{"Разом",7}");
            for (int i = 0; i < grid.GetLength(0); i++)
            {
                int rowTotal = 0;
                Console.Write($"{Fit(catNames[i], 18)}");
                for (int j = 0; j < grid.GetLength(1); j++)
                {
                    Console.Write($"{grid[i, j],5}");
                    rowTotal += grid[i, j];
                    colTotals[j] += grid[i, j];
                }
                Console.WriteLine($"{rowTotal,7}");
                grandTotal += rowTotal;
            }
            int colSum = 0;
            Console.Write($"{"Разом",-18}");
            for (int j = 0; j < colTotals.Length; j++)
            {
                Console.Write($"{colTotals[j],5}");
                colSum += colTotals[j];
            }
            Console.WriteLine($"{grandTotal,7}");
            Console.WriteLine($"Сума рядків: {grandTotal}; сума стовпців: {colSum}");
            Console.WriteLine(grandTotal == colSum ? "Підсумки збігаються." : "Помилка підсумків.");
        }
        // Видалення зайвих пробілів
        static string Normalize(string input)
        {
            if (input == null) return "";
            string result = input.Trim();
            while (result.Contains("  ")) result = result.Replace("  ", " ");
            return result;
        }
        // Перевірка прізвища викладача
        static bool LooksLikeName(string value)
        {
            int letters = 0;
            for (int i = 0; i < value.Length; i++)
            {
                char c = value[i];
                if (char.IsLetter(c)) letters++;
                else if (c != ' ' && c != '-' && c != '\'' && c != '’') return false;
            }
            return letters >= 2;
        }
        static string ReadText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string s = Normalize(Console.ReadLine());
                if (s != "" && (prompt != "Викладач: " || LooksLikeName(s))) return s;
                Console.WriteLine("Некоректне текстове значення.");
            }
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
            if (!HasActive()) { Console.WriteLine("Немає активних типів."); return; }
            SaveLesson(ReadText("Дисципліна: "), ReadText("Викладач: "), ReadText("Група: "), ReadDay(), ReadInt("Пара: ", 1, 8), ReadText("Аудиторія: "), ReadCategory());
            Console.WriteLine("Запис додано.");
        }
        // Обрізання або доповнення рядка до заданої ширини
        static string Fit(string value, int width)
        {
            if (value.Length <= width) return value.PadRight(width);
            return value.Substring(0, width - 1) + "…";
        }
        static void Header() { Console.WriteLine("Код  Дисципліна        Викладач     Група    День         Пара Ауд. Тип"); }
        static void PrintRow(int i)
        {
            Console.WriteLine($"{ids[i],3}  {Fit(subjects[i], 17)} {Fit(teachers[i], 12)} {Fit(groups[i], 8)} {Fit(days[i], 12)} {numbers[i],4} {Fit(rooms[i], 4)} {Fit(CategoryName(typeIds[i]), 16)}");
        }
        static void ShowLessons()
        {
            if (count == 0) { Console.WriteLine("Сховище порожнє."); return; }
            Header(); for (int i = 0; i < count; i++) PrintRow(i);
        }
        static void FillExamples()
        {
            if (!IsActive(1) || !IsActive(2) || !IsActive(3)) { Console.WriteLine("Для прикладів потрібні активні типи 1–3."); return; }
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
        static bool Matches(string value, string query, bool start)
        {
            value = Normalize(value);
            if (start) return value.StartsWith(query, StringComparison.OrdinalIgnoreCase);
            return value.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
        }
        static void Search()
        {
            int mode = ReadInt("1 — дисципліна; 2 — діапазон пар; 3 — усі текстові поля: ", 1, 3);
            string query = ""; int from = 0, to = 0; bool start = false;
            if (mode != 2)
            {
                Console.Write("Запит: "); query = Normalize(Console.ReadLine());
                if (query == "") { Console.WriteLine("Нічого шукати."); return; }
                start = ReadInt("1 — будь-де; 2 — з початку: ", 1, 2) == 2;
            }
            else
            {
                from = ReadInt("Від: ", 1, 8); to = ReadInt("До: ", 1, 8);
                if (from > to) { Console.WriteLine("Неправильний діапазон."); return; }
            }
            int found = 0;
            for (int i = 0; i < count; i++)
            {
                string fields = "";
                if (mode != 2 && Matches(subjects[i], query, start)) fields += "Дисципліна; ";
                if (mode == 3)
                {
                    if (Matches(teachers[i], query, start)) fields += "Викладач; ";
                    if (Matches(groups[i], query, start)) fields += "Група; ";
                    if (Matches(days[i], query, start)) fields += "День; ";
                    if (Matches(rooms[i], query, start)) fields += "Аудиторія; ";
                    if (Matches(CategoryName(typeIds[i]), query, start)) fields += "Тип; ";
                }
                if (fields != "" || (mode == 2 && numbers[i] >= from && numbers[i] <= to))
                {
                    if (found == 0) Header();
                    PrintRow(i);
                    if (fields != "") Console.WriteLine("Збіг: " + fields);
                    found++;
                }
            }
            if (found == 0) Console.WriteLine("Нічого не знайдено.");
            else Console.WriteLine($"Знайдено: {found}");
        }
        // Порожній Enter зберігає попереднє значення
        static string EditText(string prompt, string old)
        {
            while (true)
            {
                Console.Write($"{prompt} [{old}]: ");
                string s = Normalize(Console.ReadLine());
                if (s == "") return old;
                if (prompt != "Викладач" || LooksLikeName(s)) return s;
                Console.WriteLine("Некоректне прізвище.");
            }
        }
        static int EditInt(string prompt, int old, int min, int max)
        {
            while (true)
            {
                string s = EditText(prompt, old.ToString()); int n;
                if (int.TryParse(s, out n) && n >= min && n <= max) return n;
                Console.WriteLine("Неправильне число.");
            }
        }
        static void EditLesson()
        {
            if (count == 0) { Console.WriteLine("Сховище порожнє."); return; }
            int i = FindById(ReadInt("Код: ", 1, int.MaxValue));
            if (i == -1) { Console.WriteLine("Запису немає."); return; }
            subjects[i] = EditText("Дисципліна", subjects[i]);
            teachers[i] = EditText("Викладач", teachers[i]);
            groups[i] = EditText("Група", groups[i]);
            while (true)
            {
                string s = EditText("День", days[i]).ToLower();
                if (ValidDay(s)) { days[i] = s; break; }
                Console.WriteLine("Неправильний день.");
            }
            numbers[i] = EditInt("Пара", numbers[i], 1, 8);
            rooms[i] = EditText("Аудиторія", rooms[i]);
            typeIds[i] = EditCategory(typeIds[i]);
            Console.WriteLine("Запис змінено."); Header(); PrintRow(i);
        }
        // Зсув усіх паралельних масивів
        static void DeleteLesson()
        {
            if (count == 0) { Console.WriteLine("Сховище порожнє."); return; }
            int id = ReadInt("Код: ", 1, int.MaxValue), index = FindById(id);
            if (index == -1) { Console.WriteLine("Запису немає."); return; }
            Console.Write($"Видалити запис №{id}? (так/ні): ");
            if (Normalize(Console.ReadLine()).ToLower() != "так") { Console.WriteLine("Скасовано."); return; }
            for (int i = index; i < count - 1; i++)
            {
                ids[i] = ids[i + 1]; subjects[i] = subjects[i + 1]; teachers[i] = teachers[i + 1]; groups[i] = groups[i + 1];
                days[i] = days[i + 1]; numbers[i] = numbers[i + 1]; rooms[i] = rooms[i + 1]; typeIds[i] = typeIds[i + 1];
            }
            count--; Console.WriteLine($"Видалено №{id}. Залишилося: {count}"); ShowLessons();
        }
        // Підсумки за один прохід записів
        static void Calculate(out int total, out int min, out int max, out int minId, out int maxId, out double average, out string[] names, out int[] hours, out int teacherCount)
        {
            total = count; min = max = numbers[0]; minId = maxId = ids[0];
            int sum = 0; names = new string[Capacity]; hours = new int[Capacity]; teacherCount = 0;
            for (int i = 0; i < count; i++)
            {
                int n = numbers[i]; sum += n;
                if (n < min) { min = n; minId = ids[i]; }
                if (n > max) { max = n; maxId = ids[i]; }
                int j = 0;
                while (j < teacherCount && names[j].ToLower() != teachers[i].ToLower()) j++;
                if (j == teacherCount) { names[j] = teachers[i]; teacherCount++; }
                hours[j] += 2;
            }
            average = (double)sum / count;
        }
        static void ShowSummary()
        {
            if (count == 0) { Console.WriteLine("Сховище порожнє."); return; }
            Calculate(out int total, out int min, out int max, out int minId, out int maxId, out double average, out string[] names, out int[] hours, out int teacherCount);
            Console.WriteLine($"Записів: {total}");
            Console.WriteLine($"Мінімум: {min}, код {minId}; максимум: {max}, код {maxId}");
            Console.WriteLine($"Середній номер пари: {average:F2}");
            for (int j = 0; j < teacherCount; j++) Console.WriteLine($"{names[j]}: {hours[j]} год.");
        }
    }
}
