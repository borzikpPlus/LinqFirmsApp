using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

class Employee
{
    public string FullName { get; set; }
    public string Position { get; set; }
    public string Phone { get; set; }
    public string Email { get; set; }
    public decimal Salary { get; set; }

    public override string ToString()
    {
        return $"{FullName}, {Position}, тел. {Phone}, {Email}, зарплата {Salary} грн";
    }
}

class Firm
{
    public string Name { get; set; }
    public DateTime FoundedDate { get; set; }
    public string Profile { get; set; }
    public string Director { get; set; }
    public int EmployeesCount { get; set; }
    public string Address { get; set; }
    public List<Employee> Employees { get; set; } = new List<Employee>();

    public int DaysFromFoundation => (DateTime.Today - FoundedDate).Days;

    public override string ToString()
    {
        return $"{Name}, заснована {FoundedDate:dd.MM.yyyy}, профіль: {Profile}, директор: {Director}, працівників: {EmployeesCount}, адреса: {Address}";
    }
}

class Program
{
    static void Show<T>(string title, IEnumerable<T> items)
    {
        Console.WriteLine(title);
        foreach (T item in items)
        {
            Console.WriteLine($"  {item}");
        }
        Console.WriteLine();
    }

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        Firm[] firms =
        {
            new Firm
            {
                Name = "Fresh Food Ltd",
                FoundedDate = new DateTime(2015, 4, 10),
                Profile = "Харчування",
                Director = "John White",
                EmployeesCount = 120,
                Address = "Лондон, Oxford Street, 15",
                Employees = new List<Employee>
                {
                    new Employee { FullName = "Lionel Grant", Position = "Менеджер", Phone = "234-56-78", Email = "lionel.grant@freshfood.com", Salary = 42000 },
                    new Employee { FullName = "Diana Moore", Position = "Шеф-кухар", Phone = "067-123-45-67", Email = "diana.moore@freshfood.com", Salary = 38000 }
                }
            },
            new Firm
            {
                Name = "Smart Marketing Group",
                FoundedDate = new DateTime(2018, 9, 1),
                Profile = "Маркетинг",
                Director = "Олена Коваленко",
                EmployeesCount = 85,
                Address = "Київ, вул. Хрещатик, 22",
                Employees = new List<Employee>
                {
                    new Employee { FullName = "Олена Бондар", Position = "Маркетолог", Phone = "050-231-11-22", Email = "olena.bondar@smartmg.ua", Salary = 30000 },
                    new Employee { FullName = "Дмитро Кравець", Position = "Менеджер", Phone = "236-14-90", Email = "dima.kravets@smartmg.ua", Salary = 35000 }
                }
            },
            new Firm
            {
                Name = "CodeLab",
                FoundedDate = new DateTime(2012, 2, 20),
                Profile = "IT",
                Director = "Андрій Мельник",
                EmployeesCount = 450,
                Address = "Львів, вул. Городоцька, 7",
                Employees = new List<Employee>
                {
                    new Employee { FullName = "Андрій Ткаченко", Position = "Розробник", Phone = "097-555-12-34", Email = "andriy.tkachenko@codelab.ua", Salary = 65000 },
                    new Employee { FullName = "Ірина Савчук", Position = "Тестувальник", Phone = "233-40-50", Email = "iryna.savchuk@codelab.ua", Salary = 40000 },
                    new Employee { FullName = "Lionel Petit", Position = "Менеджер", Phone = "063-777-88-99", Email = "l.petit@codelab.ua", Salary = 48000 }
                }
            },
            new Firm
            {
                Name = "White Rabbit Studio",
                FoundedDate = new DateTime(2020, 6, 15),
                Profile = "Маркетинг",
                Director = "Robert Black",
                EmployeesCount = 150,
                Address = "Лондон, Baker Street, 221",
                Employees = new List<Employee>
                {
                    new Employee { FullName = "Sarah Collins", Position = "Дизайнер", Phone = "020-7946-0011", Email = "sarah.collins@whiterabbit.co.uk", Salary = 45000 },
                    new Employee { FullName = "Mark Evans", Position = "Менеджер", Phone = "020-7946-0023", Email = "mark.evans@whiterabbit.co.uk", Salary = 47000 }
                }
            },
            new Firm
            {
                Name = "Food Express",
                FoundedDate = new DateTime(2019, 11, 5),
                Profile = "Доставка",
                Director = "Emily White",
                EmployeesCount = 320,
                Address = "Одеса, вул. Дерибасівська, 3",
                Employees = new List<Employee>
                {
                    new Employee { FullName = "Тарас Гнатюк", Position = "Кур'єр", Phone = "093-444-55-66", Email = "taras.gnatyuk@foodexpress.ua", Salary = 22000 },
                    new Employee { FullName = "Діана Литвин", Position = "Оператор", Phone = "231-77-88", Email = "diana.lytvyn@foodexpress.ua", Salary = 25000 }
                }
            },
            new Firm
            {
                Name = "NetBridge",
                FoundedDate = DateTime.Today.AddDays(-123),
                Profile = "IT",
                Director = "Марко Шевчук",
                EmployeesCount = 25,
                Address = "Харків, просп. Науки, 14",
                Employees = new List<Employee>
                {
                    new Employee { FullName = "Олег Руденко", Position = "Розробник", Phone = "068-321-00-11", Email = "oleg.rudenko@netbridge.ua", Salary = 55000 }
                }
            }
        };

        DateTime twoYearsAgo = DateTime.Today.AddYears(-2);

        Console.WriteLine("Завдання 1. Синтаксис запитів LINQ\n");

        Show("Усі фірми:",
            from f in firms
            select f);

        Show("Фірми, які мають у назві слово «Food»:",
            from f in firms
            where f.Name.Contains("Food")
            select f);

        Show("Фірми, які працюють у галузі маркетингу:",
            from f in firms
            where f.Profile == "Маркетинг"
            select f);

        Show("Фірми, які працюють у галузі маркетингу або IT:",
            from f in firms
            where f.Profile == "Маркетинг" || f.Profile == "IT"
            select f);

        Show("Фірми з кількістю працівників більше 100:",
            from f in firms
            where f.EmployeesCount > 100
            select f);

        Show("Фірми з кількістю працівників від 100 до 300:",
            from f in firms
            where f.EmployeesCount >= 100 && f.EmployeesCount <= 300
            select f);

        Show("Фірми, які знаходяться в Лондоні:",
            from f in firms
            where f.Address.StartsWith("Лондон")
            select f);

        Show("Фірми, в яких прізвище директора White:",
            from f in firms
            where f.Director.EndsWith(" White")
            select f);

        Show("Фірми, засновані більше двох років тому:",
            from f in firms
            where f.FoundedDate < twoYearsAgo
            select f);

        Show("Фірми, з дня заснування яких минуло 123 дні:",
            from f in firms
            where f.DaysFromFoundation == 123
            select f);

        Show("Фірми, в яких прізвище директора Black і в назві є слово «White»:",
            from f in firms
            where f.Director.EndsWith(" Black") && f.Name.Contains("White")
            select f);

        Console.WriteLine("Завдання 2. Синтаксис методів розширень\n");

        Show("Усі фірми:", firms.Select(f => f));

        Show("Фірми, які мають у назві слово «Food»:", firms.Where(f => f.Name.Contains("Food")));

        Show("Фірми, які працюють у галузі маркетингу:", firms.Where(f => f.Profile == "Маркетинг"));

        Show("Фірми, які працюють у галузі маркетингу або IT:", firms.Where(f => f.Profile == "Маркетинг" || f.Profile == "IT"));

        Show("Фірми з кількістю працівників більше 100:", firms.Where(f => f.EmployeesCount > 100));

        Show("Фірми з кількістю працівників від 100 до 300:", firms.Where(f => f.EmployeesCount >= 100 && f.EmployeesCount <= 300));

        Show("Фірми, які знаходяться в Лондоні:", firms.Where(f => f.Address.StartsWith("Лондон")));

        Show("Фірми, в яких прізвище директора White:", firms.Where(f => f.Director.EndsWith(" White")));

        Show("Фірми, засновані більше двох років тому:", firms.Where(f => f.FoundedDate < twoYearsAgo));

        Show("Фірми, з дня заснування яких минуло 123 дні:", firms.Where(f => f.DaysFromFoundation == 123));

        Show("Фірми, в яких прізвище директора Black і в назві є слово «White»:", firms.Where(f => f.Director.EndsWith(" Black") && f.Name.Contains("White")));

        Console.WriteLine("Завдання 3. Працівники фірм\n");

        string firmName = "CodeLab";
        decimal minSalary = 45000;

        Show($"Усі працівники фірми {firmName}:",
            from f in firms
            where f.Name == firmName
            from e in f.Employees
            select e);

        Show($"Працівники фірми {firmName} із зарплатою більше {minSalary} грн:",
            from f in firms
            where f.Name == firmName
            from e in f.Employees
            where e.Salary > minSalary
            select e);

        Show("Працівники всіх фірм на посаді «Менеджер»:",
            from f in firms
            from e in f.Employees
            where e.Position == "Менеджер"
            select e);

        Show("Працівники, в яких телефон починається з «23»:",
            from f in firms
            from e in f.Employees
            where e.Phone.StartsWith("23")
            select e);

        Show("Працівники, в яких Email починається з «di»:",
            from f in firms
            from e in f.Employees
            where e.Email.StartsWith("di")
            select e);

        Show("Працівники з ім'ям Lionel:",
            from f in firms
            from e in f.Employees
            where e.FullName.StartsWith("Lionel ")
            select e);
    }
}
