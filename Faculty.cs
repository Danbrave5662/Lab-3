using System;
using System.IO;

public class Faculty
{
    private string name;
    private int departmentsCount;
    private int specialtiesCount;
    private int totalStudents;

    public Faculty() { name = ""; departmentsCount = 0; specialtiesCount = 0; totalStudents = 0; }

    public Faculty(string name, int depts, int specs, int students)
    {
        this.name = name; departmentsCount = depts; specialtiesCount = specs; totalStudents = students;
    }

    public string Name { get => name; set => name = value; }
    public int DepartmentsCount { get => departmentsCount; set => departmentsCount = value; }
    public int SpecialtiesCount { get => specialtiesCount; set => specialtiesCount = value; }
    public int TotalStudents { get => totalStudents; set => totalStudents = value; }

    public void Input()
    {
        Console.Write("Назва факультету: "); name = Console.ReadLine();
        Console.Write("Кількість кафедр: "); departmentsCount = int.Parse(Console.ReadLine());
        Console.Write("Кількість спеціальностей: "); specialtiesCount = int.Parse(Console.ReadLine());
        Console.Write("Загальна кількість студентів: "); totalStudents = int.Parse(Console.ReadLine());
    }

    public void Print()
    {
        Console.WriteLine($"Факультет: {name}, Кафедр: {departmentsCount}, Спеціальностей: {specialtiesCount}, Студентів: {totalStudents}");
    }

    public void WriteToFile(string filePath)
    {
        using (StreamWriter writer = new StreamWriter(filePath, true))
            writer.WriteLine($"Факультет: {name} | Кафедр: {departmentsCount} | Спеціальностей: {specialtiesCount}");
        Console.WriteLine("Дані факультету успішно записано у файл.");
    }

    public void AdjustDepartments()
    {
        int maxAllowed = totalStudents / 200;
        if (specialtiesCount > maxAllowed)
        {
            Console.WriteLine($"Увага: Недостатньо студентів для {specialtiesCount} спеціальностей (мін. 200 на кожну).");
            specialtiesCount = maxAllowed;
            departmentsCount = maxAllowed;
            Console.WriteLine($"Кількість спеціальностей та кафедр примусово обмежена до: {maxAllowed}");
        }
        else
        {
            departmentsCount = specialtiesCount; // 1 спеціальність = 1 кафедра
            Console.WriteLine("Умова (200 студентів на спеціальність) виконується.");
        }
    }
}