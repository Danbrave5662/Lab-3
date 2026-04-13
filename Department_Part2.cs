using System;

public partial class Department
{
    public void CalculateWorkload()
    {
        Console.WriteLine($"\n--- Аналіз навантаження кафедри {name} ---");
        int requiredTeachers = studentsCount / 10;
        Console.WriteLine($"Необхідна кількість викладачів (співвідношення 10:1): {requiredTeachers}. Фактично: {teachersCount}");

        if (teachersCount > 0)
        {
            double averageWorkload = (double)totalWorkloadHours / teachersCount;
            Console.WriteLine($"Середнє навантаження на 1 викладача: {Math.Round(averageWorkload, 2)} год/рік");

            if (averageWorkload > 600)
                Console.WriteLine("Увага! Перевищено максимальне навантаження (600 годин).");
            else
                Console.WriteLine("Навантаження в межах норми.");
        }
    }
}