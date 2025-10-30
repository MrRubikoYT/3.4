using System;
using System.Collections.Generic;
using System.Linq;

public class Journalist
{
    public string Name { get; set; }
    public decimal Salary { get; set; }

    public Journalist(string name, decimal salary)
    {
        Name = name;
        Salary = salary;
    }
}

public class Newspaper
{
    public string Title { get; set; }
    public int Circulation { get; set; }
    public int Pages { get; set; }
    public List<Journalist> Journalists { get; set; }

    public Newspaper()
    {
        Journalists = new List<Journalist>();
    }

    // Метод для инициализации всех полей
    public void Initialize(string title, int circulation, int pages, List<Journalist> journalists)
    {
        Title = title;
        Circulation = circulation;
        Pages = pages;
        Journalists = journalists;
    }

    // Метод для получения полной информации о газете
    public string GetInfo()
    {
        string journalistInfo = string.Join(", ", Journalists.Select(j => $"{j.Name} (Зарплата: {j.Salary})"));
        return $"Название: {Title}, Тираж: {Circulation}, Количество полос: {Pages}, Журналисты: [{journalistInfo}]";
    }

    // Метод для подсчета общей суммы зарплат всех журналистов
    public decimal TotalSalaries()
    {
        return Journalists.Sum(j => j.Salary);
    }

    // Метод для выяснения, кто из журналистов получает маленькую зарплату
    public List<string> GetLowSalaryJournalists()
    {
        decimal averageSalary = Journalists.Average(j => j.Salary);
        return Journalists.Where(j => j.Salary < averageSalary).Select(j => j.Name).ToList();
    }

    // Метод для увеличения маленькой зарплаты на k%
    public void IncreaseLowSalaries(decimal k)
    {
        decimal averageSalary = Journalists.Average(j => j.Salary);
        foreach (var journalist in Journalists.Where(j => j.Salary < averageSalary))
        {
            journalist.Salary += journalist.Salary * (k / 100);
        }
    }

    // Метод для уменьшения большой зарплаты на p%
    public void DecreaseHighSalaries(decimal p)
    {
        decimal averageSalary = Journalists.Average(j => j.Salary);
        foreach (var journalist in Journalists.Where(j => j.Salary > averageSalary))
        {
            journalist.Salary -= journalist.Salary * (p / 100);
        }
    }

    // Метод для выяснения, кто из журналистов получает зарплату, равную заданной величине
    public List<string> GetJournalistsWithSalary(decimal salary)
    {
        return Journalists.Where(j => j.Salary == salary).Select(j => j.Name).ToList();
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Создание нескольких объектов класса «Редакция газеты»
        var journalist1 = new Journalist("Иванов И.И.", 30000);
        var journalist2 = new Journalist("Петров П.П.", 25000);
        var journalist3 = new Journalist("Сидоров С.С.", 35000);

        var newspaper = new Newspaper();
        newspaper.Initialize("Новости дня", 10000, 12, new List<Journalist> { journalist1, journalist2, journalist3 });

        // Проверка работоспособности всех методов
        Console.WriteLine(newspaper.GetInfo());
        Console.WriteLine($"Общая сумма зарплат: {newspaper.TotalSalaries()}");

        var lowSalaryJournalists = newspaper.GetLowSalaryJournalists();
        Console.WriteLine("Журналисты с маленькой зарплатой: " + string.Join(", ", lowSalaryJournalists));

        newspaper.IncreaseLowSalaries(10);
        Console.WriteLine("После увеличения маленькой зарплаты на 10%:");
        Console.WriteLine(newspaper.GetInfo());

        newspaper.DecreaseHighSalaries(5);
        Console.WriteLine("После уменьшения большой зарплаты на 5%:");
        Console.WriteLine(newspaper.GetInfo());

        var specificSalaryJournalists = newspaper.GetJournalistsWithSalary(30000);
        Console.WriteLine("Журналисты с зарплатой 30000: " + string.Join(", ", specificSalaryJournalists));
    }
}
