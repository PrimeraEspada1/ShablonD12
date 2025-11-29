using System;

public class Candidate
{
    public string Name { get; set; }
    public string Skills { get; set; }
}

public class HiringService
{
    public bool HasMatchingVacancy(Candidate candidate)
    {
        return candidate.Skills.Contains("C#") ||
               candidate.Skills.Contains("Python");
    }

    public void ScheduleInterview(Candidate candidate)
    {
        Console.WriteLine($"Собеседование назначено для: {candidate.Name}");
    }

    public bool EvaluateInterview(Candidate candidate)
    {
        return candidate.Name.Length > 3;
    }

    public void SendOffer(Candidate candidate)
    {
        Console.WriteLine($"Оффер отправлен кандидату: {candidate.Name}");
    }

    public void RegisterEmployee(Candidate candidate)
    {
        Console.WriteLine($"Создан профиль сотрудника: {candidate.Name}");
    }

    public void HiringProcess(Candidate candidate)
    {
        Console.WriteLine("=== Процесс Найма ===");

        if (!HasMatchingVacancy(candidate))
        {
            Console.WriteLine("Подходящей вакансии нет. Отказ.");
            return;
        }

        ScheduleInterview(candidate);

        if (!EvaluateInterview(candidate))
        {
            Console.WriteLine("Кандидат не прошёл собеседование.");
            return;
        }

        SendOffer(candidate);
        RegisterEmployee(candidate);

        Console.WriteLine("Кандидат успешно нанят!");
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        Candidate candidate = new Candidate
        {
            Name = "Alex",
            Skills = "C#, SQL"
        };

        HiringService hiringService = new HiringService();
        hiringService.HiringProcess(candidate);

        Console.WriteLine("\nНажмите любую клавишу...");
        Console.ReadKey();
    }
}