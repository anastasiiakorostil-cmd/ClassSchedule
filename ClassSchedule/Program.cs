using System;
using System.Text;
using System.IO;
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
        const int UserCapacity = 100;
        static int[] userIds = new int[UserCapacity], hashes = new int[UserCapacity];
        static string[] logins = new string[UserCapacity], fullNames = new string[UserCapacity], roles = new string[UserCapacity];
        static bool[] userActive = new bool[UserCapacity];
        static int userCount = 0, nextUserId = 1, currentUser = -1;
        static bool dirty = false;
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            SaveCategory("Лекція"); SaveCategory("Практична");
            SaveCategory("Лабораторна"); SaveCategory("Семінар");
            Console.WriteLine(PathTo("records.txt"));
            Console.WriteLine(PathTo("categories.txt"));
            Console.WriteLine(PathTo("users.txt"));
            LoadAll();
            while (true)
            {
                Console.WriteLine("1 — вхід; 2 — реєстрація; 0 — вихід");
                string choice = Console.ReadLine();
                if (choice == "0") { if (ConfirmExit()) return; else continue; }
                if (choice == "2") Register();
                else if (choice == "1")
                {
                    currentUser = Login();
                    if (currentUser >= 0)
                    {
                        Console.WriteLine($"Вхід успішний. Роль: {roles[currentUser]}");
                        AppMenu(); currentUser = -1;
                    }
                }
            }
        }
        static void AppMenu()
        {
            while (true)
            {
                Console.WriteLine("1 — записи; 3 — пошук; 6 — зведена таблиця; 12 — підсумки");
                if (roles[currentUser] == "адміністратор") Console.WriteLine("2 — додати; 4 — змінити; 5 — видалити; 7 — зберегти; 8 — завантажити; 13 — довідник; 14 — приклади; 9 — CSV; 10 — коди символів");
                Console.WriteLine("11 — змінити пароль; 0 — вийти з облікового запису");
                switch (Console.ReadLine())
                {
                    case "1": ShowLessons(); break;
                    case "2": AddLesson(); break;
                    case "3": Search(); break;
                    case "4": EditLesson(); break;
                    case "5": DeleteLesson(); break;
                    case "6": ShowGrid(); break;
                    case "12": ShowSummary(); break;
                    case "7": if (IsAdmin()) SaveAll(); break;
                    case "8": if (IsAdmin() && ConfirmExit()) { LoadAll(); return; } break;
                    case "13": CategoryMenu(); break;
                    case "14": FillExamples(); break;
                    case "9": CsvMenu(); break;
                    case "10": if (IsAdmin()) ShowCodes(); break;
                    case "11": ChangePassword(); break;
                    case "0": return;
                    default: Console.WriteLine("Немає такого пункту."); break;
                }
                Console.WriteLine("Натисніть будь-яку клавішу...");
                Console.ReadKey(true); Console.Clear();
            }
        }
        // Навчальний відбиток пароля
        static int PasswordHash(string password)
        {
            int hash = 7;
            for (int i = 0; i < password.Length; i++)
                hash = unchecked(hash * 31 + (int)password[i]);
            return hash;
        }
        // Введення пароля із зірочками
        static string ReadPassword(string prompt)
        {
            Console.Write(prompt);
            string password = "";
            while (true)
            {
                ConsoleKeyInfo key = Console.ReadKey(true);
                if (key.Key == ConsoleKey.Enter) { Console.WriteLine(); return password; }
                if (key.Key == ConsoleKey.Backspace)
                {
                    if (password.Length > 0) { password = password.Substring(0, password.Length - 1); Console.Write("\b \b"); }
                }
                else if (!char.IsControl(key.KeyChar)) { password += key.KeyChar; Console.Write("*"); }
            }
        }
        static void SaveUser(string login, int hash, string name, string role)
        {
            userIds[userCount] = nextUserId++;
            logins[userCount] = login; hashes[userCount] = hash;
            fullNames[userCount] = name; roles[userCount] = role;
            userActive[userCount] = true; userCount++; dirty = true;
        }
        static void EnsureAdmin()
        {
            if (userCount == 0) SaveUser("admin", PasswordHash("admin123"), "Адміністратор", "адміністратор");
        }
        // Реєстрація звичайного користувача
        static bool Register()
        {
            if (userCount == UserCapacity) { Console.WriteLine("Сховище заповнене."); return false; }
            string login = ReadText("Логін: ");
            if (login.Length < 3 || login.Length > 20) { Console.WriteLine("Логін: 3–20 символів."); return false; }
            for (int i = 0; i < userCount; i++)
                if (string.Equals(logins[i], login, StringComparison.OrdinalIgnoreCase))
                { Console.WriteLine("Такий логін уже зайнятий."); return false; }
            string password = ReadPassword("Пароль: ");
            if (password.Length < 4) { Console.WriteLine("Пароль закороткий."); return false; }
            string name = ReadText("Прізвище та ім'я: ");
            if (!LooksLikeName(name) || name.Length > 40) { Console.WriteLine("Некоректне ім'я."); return false; }
            SaveUser(login, PasswordHash(password), name, "користувач");
            Console.WriteLine($"Користувача {login} створено."); return true;
        }
        // Перевірка логіна та відбитка
        static int Login()
        {
            string login = ReadText("Логін: ");
            int hash = PasswordHash(ReadPassword("Пароль: "));
            for (int i = 0; i < userCount; i++)
                if (string.Equals(logins[i], login, StringComparison.OrdinalIgnoreCase) && hashes[i] == hash && userActive[i]) return i;
            Console.WriteLine("Неправильний логін або пароль."); return -1;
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
        static bool IsAdmin()
        {
            if (currentUser >= 0 && userActive[currentUser] && roles[currentUser] == "адміністратор") return true;
            Console.WriteLine("Доступ заборонено."); return false;
        }
        static void ChangePassword()
        {
            if (currentUser < 0 || !userActive[currentUser]) return;
            if (PasswordHash(ReadPassword("Поточний пароль: ")) != hashes[currentUser]) { Console.WriteLine("Неправильний пароль."); return; }
            string first = ReadPassword("Новий пароль: ");
            string second = ReadPassword("Повторіть пароль: ");
            if (first.Length < 4 || first != second) { Console.WriteLine("Паролі не збігаються або закороткі."); return; }
            hashes[currentUser] = PasswordHash(first); dirty = true; Console.WriteLine("Пароль змінено.");
        }
        // Збереження позиції довідника
        static void SaveCategory(string name)
        {
            catIds[catCount] = nextCatId++;
            catNames[catCount] = name;
            catActive[catCount] = true;
            catCount++; dirty = true;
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
            if (!IsAdmin()) return;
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
            if (!IsAdmin()) return;
            ShowCategories(false);
            int i = CategoryIndex(ReadInt("Код типу: ", 1, int.MaxValue));
            if (i == -1) { Console.WriteLine("Типу немає."); return; }
            catActive[i] = false; dirty = true;
            Console.WriteLine("Тип вимкнено.");
        }
        static void CategoryMenu()
        {
            if (!IsAdmin()) return;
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
                if (s != "" && !s.Contains(";") && (prompt != "Викладач: " || LooksLikeName(s))) return s;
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
            ids[count] = nextId++; subjects[count] = subject; teachers[count] = teacher; groups[count] = group; days[count] = day; numbers[count] = number; rooms[count] = room; typeIds[count] = type; count++; dirty = true;
        }
        static void AddLesson()
        {
            if (!IsAdmin()) return;
            if (count == Capacity) { Console.WriteLine("Сховище заповнене."); return; }
            if (nextId == int.MaxValue) { Console.WriteLine("Вичерпано коди."); return; }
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
            if (!IsAdmin()) return;
            if (!IsActive(1) || !IsActive(2) || !IsActive(3)) { Console.WriteLine("Для прикладів потрібні активні типи 1–3."); return; }
            if (Capacity - count < 6) { Console.WriteLine("Недостатньо місця."); return; }
            if (nextId > int.MaxValue - 6) { Console.WriteLine("Вичерпано коди."); return; }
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
                if (!s.Contains(";") && (prompt != "Викладач" || LooksLikeName(s))) return s;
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
            if (!IsAdmin()) return;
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
            dirty = true; Console.WriteLine("Запис змінено."); Header(); PrintRow(i);
        }
        // Зсув усіх паралельних масивів
        static void DeleteLesson()
        {
            if (!IsAdmin()) return;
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
            count--; dirty = true; Console.WriteLine($"Видалено №{id}. Залишилося: {count}"); ShowLessons();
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
        static string PathTo(string name)
        {
            return Path.Combine(AppContext.BaseDirectory, name);
        }
        // Запис усіх заповнених рядків у UTF-8
        static bool WriteLines(string name, string[] lines)
        {
            try
            {
                File.WriteAllLines(PathTo(name), lines, Encoding.UTF8);
                Console.WriteLine($"{name}: збережено {lines.Length}.");
                return true;
            }
            catch (IOException e) { Console.WriteLine(e.Message); }
            catch (UnauthorizedAccessException e) { Console.WriteLine(e.Message); }
            return false;
        }
        static bool ReadLines(string name, out string[] lines)
        {
            lines = new string[0];
            if (!File.Exists(PathTo(name)))
            {
                Console.WriteLine($"{name}: файл не знайдено."); return false;
            }
            try { lines = File.ReadAllLines(PathTo(name), Encoding.UTF8); return true; }
            catch (IOException e) { Console.WriteLine(e.Message); }
            catch (UnauthorizedAccessException e) { Console.WriteLine(e.Message); }
            return false;
        }
        static bool SaveRecords()
        {
            string[] lines = new string[count];
            for (int i = 0; i < count; i++)
                lines[i] = $"{ids[i]};{subjects[i]};{teachers[i]};{groups[i]};{days[i]};{numbers[i]};{rooms[i]};{typeIds[i]}";
            return WriteLines("records.txt", lines);
        }
        static void LoadRecords()
        {
            if (!ReadLines("records.txt", out string[] lines)) return;
            count = 0; nextId = 1;
            foreach (string line in lines)
            {
                if (line.Trim() == "") continue;
                if (count == Capacity) break;
                string[] a = line.Split(';');
                if (a.Length != 8 || !int.TryParse(a[0], out int id) || id < 1 || id == int.MaxValue || FindById(id) >= 0 || !int.TryParse(a[5], out int n) || n < 1 || n > 8 || !int.TryParse(a[7], out int type) || CategoryIndex(type) < 0 || !ValidDay(a[4]) || a[1].Trim() == "" || !LooksLikeName(a[2]) || a[3].Trim() == "" || a[6].Trim() == "") { Console.WriteLine("Пропущено пошкоджений запис."); continue; }
                ids[count] = id; subjects[count] = a[1]; teachers[count] = a[2]; groups[count] = a[3]; days[count] = a[4]; numbers[count] = n; rooms[count] = a[6]; typeIds[count] = type;
                count++; if (id >= nextId) nextId = id + 1;
            }
            Console.WriteLine($"records.txt: завантажено {count}.");
        }
        static bool SaveCategories()
        {
            string[] lines = new string[catCount];
            for (int i = 0; i < catCount; i++) lines[i] = $"{catIds[i]};{catNames[i]};{catActive[i]}";
            return WriteLines("categories.txt", lines);
        }
        static void LoadCategories()
        {
            if (!ReadLines("categories.txt", out string[] lines)) return;
            catCount = 0; nextCatId = 1;
            foreach (string line in lines)
            {
                if (line.Trim() == "") continue;
                if (catCount == CatCapacity) break;
                string[] a = line.Split(';');
                if (a.Length != 3 || !int.TryParse(a[0], out int id) || id < 1 || id == int.MaxValue || CategoryIndex(id) >= 0 || a[1].Trim() == "" || !bool.TryParse(a[2], out bool active)) continue;
                bool duplicate = false;
                for (int i = 0; i < catCount; i++) if (string.Equals(catNames[i], a[1], StringComparison.OrdinalIgnoreCase)) duplicate = true;
                if (duplicate) continue;
                catIds[catCount] = id; catNames[catCount] = a[1]; catActive[catCount] = active; catCount++;
                if (id >= nextCatId) nextCatId = id + 1;
            }
            Console.WriteLine($"categories.txt: завантажено {catCount}.");
        }
        static bool SaveUsers()
        {
            string[] lines = new string[userCount];
            for (int i = 0; i < userCount; i++) lines[i] = $"{userIds[i]};{logins[i]};{hashes[i]};{fullNames[i]};{roles[i]};{userActive[i]}";
            return WriteLines("users.txt", lines);
        }
        static void LoadUsers()
        {
            if (!ReadLines("users.txt", out string[] lines)) return;
            userCount = 0; nextUserId = 1;
            foreach (string line in lines)
            {
                if (line.Trim() == "") continue;
                if (userCount == UserCapacity) break;
                string[] a = line.Split(';');
                if (a.Length != 6 || !int.TryParse(a[0], out int id) || id < 1 || id == int.MaxValue || !int.TryParse(a[2], out int hash) || !bool.TryParse(a[5], out bool active) || (a[4] != "адміністратор" && a[4] != "користувач") || a[1].Trim() == "" || !LooksLikeName(a[3])) continue;
                bool duplicate = false;
                for (int i = 0; i < userCount; i++) if (userIds[i] == id || string.Equals(logins[i], a[1], StringComparison.OrdinalIgnoreCase)) duplicate = true;
                if (duplicate) continue;
                userIds[userCount] = id; logins[userCount] = a[1]; hashes[userCount] = hash; fullNames[userCount] = a[3]; roles[userCount] = a[4]; userActive[userCount] = active; userCount++;
                if (id >= nextUserId) nextUserId = id + 1;
            }
            Console.WriteLine($"users.txt: завантажено {userCount}.");
        }
        static bool SaveAll()
        {
            bool a = SaveCategories(); bool b = SaveRecords(); bool c = SaveUsers();
            if (a && b && c) dirty = false;
            return a && b && c;
        }
        static void LoadAll()
        {
            LoadCategories(); LoadRecords(); LoadUsers(); dirty = false; EnsureAdmin();
        }
        static bool ConfirmExit()
        {
            if (!dirty) return true;
            Console.Write("Є незбережені зміни. Зберегти? (так/ні): ");
            string answer = Normalize(Console.ReadLine()).ToLower();
            if (answer == "так") return SaveAll();
            return answer == "ні";
        }
        const string Separator = ",";
        static string Escape(string value)
        {
            if (value == null) return "";
            if (value.Contains(Separator) || value.Contains("\"") || value.Contains("\n") || value.Contains("\r"))
                return "\"" + value.Replace("\"", "\"\"") + "\"";
            return value;
        }
        static void ExportCsv()
        {
            string path = PathTo("records.csv");
            string[] lines = new string[count + 1];
            lines[0] = "Код,Дисципліна,Викладач,Група,День,Пара,Аудиторія,Тип";
            for (int i = 0; i < count; i++)
                lines[i + 1] = string.Join(Separator, ids[i].ToString(), Escape(subjects[i]), Escape(teachers[i]), Escape(groups[i]), Escape(days[i]), numbers[i].ToString(), Escape(rooms[i]), typeIds[i].ToString());
            try
            {
                File.WriteAllLines(path, lines, Encoding.UTF8);
                Console.WriteLine($"Вивантажено записів: {count}");
                Console.WriteLine($"Файл: {path}");
            }
            catch (DirectoryNotFoundException) { Console.WriteLine("Папку не знайдено."); }
            catch (UnauthorizedAccessException) { Console.WriteLine("Немає прав на запис."); }
            catch (IOException) { Console.WriteLine("Не вдалося записати файл. Можливо, він відкритий в Excel."); }
        }
        // Розбір одного рядка з урахуванням лапок
        static bool SplitCsv(string line, out string[] fields)
        {
            fields = new string[8];
            int n = 0;
            string value = "";
            bool quoted = false, closed = false;
            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];
                if (quoted)
                {
                    if (c == '"')
                    {
                        if (i + 1 < line.Length && line[i + 1] == '"') { value += '"'; i++; }
                        else { quoted = false; closed = true; }
                    }
                    else value += c;
                }
                else if (c.ToString() == Separator)
                {
                    if (n >= 7) return false;
                    fields[n++] = value; value = ""; closed = false;
                }
                else if (c == '"' && value == "" && !closed) quoted = true;
                else if (closed || c == '"') return false;
                else value += c;
            }
            if (quoted || n != 7) return false;
            fields[n] = value;
            return true;
        }
        static void ImportCsv(bool replace)
        {
            Console.Write("Шлях до CSV (Enter — records.csv): ");
            string path = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(path)) path = PathTo("records.csv");
            string[] lines;
            try { lines = File.ReadAllLines(path, Encoding.UTF8); }
            catch (FileNotFoundException) { Console.WriteLine("Файл не знайдено."); return; }
            catch (DirectoryNotFoundException) { Console.WriteLine("Папку не знайдено."); return; }
            catch (UnauthorizedAccessException) { Console.WriteLine("Немає прав на читання."); return; }
            catch (IOException) { Console.WriteLine("Не вдалося прочитати файл. Можливо, він відкритий іншою програмою."); return; }
            if (lines.Length == 0) { Console.WriteLine("Файл порожній. Дані не змінено."); return; }
            if (replace) { count = 0; nextId = 1; dirty = true; }
            int read = 0, accepted = 0, rejected = 0, overflow = 0;
            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Trim() == "") continue;
                if (i == 0 && lines[i].StartsWith("Код" + Separator)) continue;
                read++;
                string reason = "";
                int id = 0, number = 0, type = 0;
                if (!SplitCsv(lines[i], out string[] a)) reason = "неправильна кількість полів або лапки";
                else if (!int.TryParse(a[0], out id) || id < 1 || id == int.MaxValue) reason = "неправильний код";
                else if (!int.TryParse(a[5], out number) || number < 1 || number > 8) reason = "неправильний номер пари";
                else if (!int.TryParse(a[7], out type) || CategoryIndex(type) < 0) reason = "невідомий тип заняття";
                else if (!ValidDay(a[4])) reason = "неправильний день";
                else if (Normalize(a[1]) == "" || !LooksLikeName(a[2]) || Normalize(a[3]) == "" || Normalize(a[6]) == "" || lines[i].Contains(";")) reason = "некоректне текстове поле";
                else if (count == Capacity) { reason = "сховище заповнене"; overflow++; }
                else if (replace && FindById(id) >= 0) reason = "повторний код";
                else if (!replace && nextId == int.MaxValue) reason = "вичерпано коди";
                if (reason != "")
                {
                    rejected++;
                    Console.WriteLine($"Рядок {i + 1}: {reason}.");
                    continue;
                }
                if (replace)
                {
                    ids[count] = id; subjects[count] = Normalize(a[1]); teachers[count] = Normalize(a[2]); groups[count] = Normalize(a[3]); days[count] = a[4]; numbers[count] = number; rooms[count] = Normalize(a[6]); typeIds[count] = type;
                    count++; if (id >= nextId) nextId = id + 1;
                }
                else SaveLesson(Normalize(a[1]), Normalize(a[2]), Normalize(a[3]), a[4], number, Normalize(a[6]), type);
                accepted++; dirty = true;
            }
            Console.WriteLine($"Прочитано: {read}\nПрийнято: {accepted}\nВідкинуто: {rejected}\nПоза місткістю: {overflow}");
        }
        static void CsvMenu()
        {
            if (!IsAdmin()) return;
            Console.WriteLine("1 — експорт; 2 — імпорт");
            string choice = Console.ReadLine();
            if (choice == "1") ExportCsv();
            else if (choice == "2")
            {
                int mode = ReadInt("1 — додати; 2 — замінити: ", 1, 2);
                if (mode == 2 && dirty && !ConfirmExit()) return;
                ImportCsv(mode == 2);
            }
        }

    }
}
