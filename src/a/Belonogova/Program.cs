using libCompEmp;

namespace CEConsole;

internal class Program
{
    private static ApplicationContext _context = new();
    private static Repository _repo = null!;
    private static CEFactory _factory = null!;

    static void Main(string[] args)
    {
        _repo = new Repository(_context);
        _factory = new CEFactory(_repo);
        _repo.FactoryRegistration(_factory);

        while (true)
        {
            Console.Clear();
            Console.WriteLine("Меню действий ");
            Console.WriteLine("Выберите 1 для меню компаний");
            Console.WriteLine("Выберите 2 для меню сотрудников");
            Console.WriteLine("Выберите 3 для просмотра данных");
            Console.WriteLine("Выберите 4 для отчистки всех данных");
            Console.WriteLine("Выберете 0 для выхода");
            Console.Write("Выберите действие: ");

            string? choice = Console.ReadLine();
            switch (choice)
            {
                case "1": CompaniesMenu(); break;
                case "2": EmployeesMenu(); break;
                case "3": ViewData(); break;
                case "4":
                    _context.Companies.Clear();
                    Console.WriteLine("Все данные очищены! Нажмите Enter...");
                    Console.ReadLine();
                    break;
                case "0": return;
                default:
                    Console.WriteLine("Неверный ввод! Нажмите Enter...");
                    Console.ReadLine();
                    break;
            }
        }
    }

    private static void CompaniesMenu()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("Действия с компаниями");
            Console.WriteLine("Выберете 1 для создания новой компании");
            Console.WriteLine("Выберете 2 для ознокомления со списком компаний");
            Console.WriteLine("Выберете 3 для удаления компании");
            Console.WriteLine("Выберете 4 для обновления названия компании"); 
            Console.WriteLine("Выбереите 0 для выхода");
            Console.Write("Выбор: ");

            string? choice = Console.ReadLine();
            if (choice == "0") return;

            switch (choice)
            {
                case "1":
                    Console.Write("Введите название компании: ");
                    string name = Console.ReadLine() ?? "";
                    try
                    {
                        var c = _repo.AddCompany(name);
                        Console.WriteLine($"Добавлено: {c?.Name} (ID: {c?.Id})");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Ошибка: {ex.Message}");
                    }
                    break;
                case "2":
                    foreach (var c in _repo.GetCompanies())
                        Console.WriteLine($"ID: {c.Id} ... {c.Name} ... Сотрудников: {c.Employees.Count}");
                    break;
                case "3":
                    Console.Write("Введите ID компании для удаления: ");
                    if (int.TryParse(Console.ReadLine(), out int id))
                    {
                        var c = _repo.GetCompany(id);
                        if (c != null) _repo.RemoveCompany(c);
                        Console.WriteLine(c != null ? "Удалено." : "Не найдено.");
                    }
                    break;
                case "4": 
                    Console.Write("Введите ID компании для обновления: ");
                    if (int.TryParse(Console.ReadLine(), out int updId))
                    {
                        var c = _repo.GetCompany(updId);
                        if (c != null)
                        {
                            Console.Write("Введите новое название компании: ");
                            string newName = Console.ReadLine() ?? "";
                            c.Name = newName;
                            _repo.UpdateCompany(c);
                            Console.WriteLine("Компания обновлена.");
                        }
                        else Console.WriteLine("Компания не найдена.");
                    }
                    break;
            }
            Console.WriteLine("Нажмите Enter...");
            Console.ReadLine();
        }
    }

    private static void EmployeesMenu()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("Сотрудники");
            Console.WriteLine("Выберете 1 для создания нового сотрудника");
            Console.WriteLine("Выберете 2 для ознокомления со списком сотрудников компании");
            Console.WriteLine("Выберете 3 для удаления сотрудника");
            Console.WriteLine("Выберете 4 для обновления имени сотрудника"); 
            Console.WriteLine("Выберете 0 для выхода");
            Console.Write("Выбор: ");

            string? choice = Console.ReadLine();
            if (choice == "0") return;

            switch (choice)
            {
                case "1":
                    Console.Write("Введите ID компании: ");
                    if (!int.TryParse(Console.ReadLine(), out int cid)) break;
                    Console.Write("Введите имя сотрудника: ");
                    string empName = Console.ReadLine() ?? "";
                    try
                    {
                        var e = _repo.AddEmployee(empName, cid);
                        Console.WriteLine(e != null ? $"Добавлен: {e.Name} (ID: {e.Id})" : "Компания не найдена!");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Ошибка: {ex.Message}");
                    }
                    break;
                case "2":
                    Console.Write("Введите ID компании: ");
                    if (!int.TryParse(Console.ReadLine(), out int viewId)) break;
                    var comp = _repo.GetCompany(viewId);
                    if (comp != null)
                    {
                        foreach (var e in _repo.GetEmployees(comp))
                            Console.WriteLine($"ID: {e.Id} ... {e.Name}");
                    }
                    else Console.WriteLine("Компания не найдена.");
                    break;
                case "3":
                    Console.Write("Введите ID компании: ");
                    if (!int.TryParse(Console.ReadLine(), out int rCid)) break;
                    Console.Write("Введите ID сотрудника: ");
                    if (!int.TryParse(Console.ReadLine(), out int rEid)) break;
                    var rComp = _repo.GetCompany(rCid);
                    if (rComp != null)
                    {
                        var emp = _repo.GetEmployee(rEid, rCid);
                        if (emp != null) _repo.RemoveEmployee(emp, rComp);
                        Console.WriteLine(emp != null ? "Удален." : "Сотрудник не найден.");
                    }
                    break;
                case "4": 
                    Console.Write("Введите ID компании: ");
                    if (!int.TryParse(Console.ReadLine(), out int updCid)) break;
                    var updComp = _repo.GetCompany(updCid);
                    if (updComp == null) { Console.WriteLine("Компания не найдена."); break; }

                    Console.Write("Введите ID сотрудника: ");
                    if (!int.TryParse(Console.ReadLine(), out int updEid)) break;
                    var updEmp = _repo.GetEmployee(updEid, updCid);
                    if (updEmp == null) { Console.WriteLine("Сотрудник не найден."); break; }

                    Console.Write("Введите новое имя сотрудника: ");
                    string newEmpName = Console.ReadLine() ?? "";
                    updEmp.Name = newEmpName;
                    _repo.UpdateEmployee(updEmp, updComp);
                    Console.WriteLine("Сотрудник обновлен.");
                    break;
            }
            Console.WriteLine("Нажмите Enter...");
            Console.ReadLine();
        }
    }

    private static void ViewData()
    {
        Console.Clear();
        Console.WriteLine("Все данные");
        foreach (var c in _repo.GetCompanies())
        {
            Console.WriteLine($"Компания: {c.Name} (ID: {c.Id})");
            foreach (var e in c.Employees)
                Console.WriteLine($"   - Сотрудник: {e.Name} (ID: {e.Id})");
            if (c.Employees.Count == 0)
                Console.WriteLine("   (нет сотрудников)");
        }
        Console.WriteLine("\nНажмите Enter...");
        Console.ReadLine();
    }
}