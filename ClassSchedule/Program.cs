using System.Text;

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