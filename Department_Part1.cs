using System;
using System.IO;

public partial class Department
{
    private string name;
    private int teachersCount;
    private int studentsCount;
    private int disciplinesCount;
    private int totalWorkloadHours;

    public Department() { name = ""; teachersCount = 0; studentsCount = 0; disciplinesCount = 0; totalWorkloadHours = 0; }

    public Department(string name, int teachers, int students, int disciplines, int workload)
    {
        this.name = name; teachersCount = teachers; studentsCount = students; disciplinesCount = disciplines; totalWorkloadHours = workload;
    }

    public string Name { get => name; set => name = value; }
    public int TeachersCount { get => teachersCount; set => teachersCount = value; }
    public int StudentsCount { get => studentsCount; set => studentsCount = value; }
    public int DisciplinesCount { get => disciplinesCount; set => disciplinesCount = value; }
    public int TotalWorkloadHours { get => totalWorkloadHours; set => totalWorkloadHours = value; }

    public void Input()
    {
        Console.Write("Назва кафедри: "); name = Console.ReadLine();
        Console.Write("Кількість викладачів: "); teachersCount = int.Parse(Console.ReadLine());
        Console.Write("Кількість студентів: "); studentsCount = int.Parse(Console.ReadLine());
        Console.Write("Кількість дисциплін: "); disciplinesCount = int.Parse(Console.ReadLine());
        Console.Write("Загальна кількість годин навантаження: "); totalWorkloadHours = int.Parse(Console.ReadLine());
    }

    public void Print()
    {
        Console.WriteLine($"Кафедра: {name}, Викладачів: {teachersCount}, Студентів: {studentsCount}, Дисциплін: {disciplinesCount}, Годин: {totalWorkloadHours}");
    }

    public void WriteToFile(string filePath)
    {
        using (StreamWriter writer = new StreamWriter(filePath, true))
            writer.WriteLine($"Кафедра: {name} | Викладачів: {teachersCount} | Студентів: {studentsCount} | Годин: {totalWorkloadHours}");
        Console.WriteLine($"Дані кафедри {name} успішно записано у файл.");
    }

    public class BranchChair
    {
        public string CompanyName { get; set; }
        public double Rating { get; set; }
        public decimal FundingVolume { get; set; }

        public BranchChair(string companyName, double rating, decimal fundingVolume)
        {
            CompanyName = companyName; Rating = rating; FundingVolume = fundingVolume;
        }

        public double ImproveQuality(double fact, double baseVal, double norm)
        {
            if (norm - baseVal == 0) return 0;
            double kpi = ((fact - baseVal) / (norm - baseVal)) * 100.0;
            Console.WriteLine($"Індекс KPI для філії {CompanyName}: {Math.Round(kpi, 2)}%");
            return kpi;
        }

        public void OptimizeCosts()
        {
            Random rnd = new Random();
            double totalSavings = rnd.Next(1000, 10000) + rnd.Next(5000, 50000) + rnd.Next(2000, 20000);
            Console.WriteLine($"--- Оптимізація витрат ({CompanyName}) ---");
            Console.WriteLine($"Загальна економія склала: {totalSavings} грн.");
        }
    }
}