using System;

public static class CompanyProject
{
    // Завдання 1: Масиви (Сума та кількість в діапазоні [a, b])
    public static void Task1_ArrayRange(double[] array, double a, double b)
    {
        Console.WriteLine($"\n--- Завдання 1 (Масиви) ---");
        int count = 0;
        double sum = 0;

        foreach (double x in array)
        {
            if (x >= a && x <= b)
            {
                sum += x;
                count++;
            }
        }

        Console.WriteLine($"Діапазон: [{a}, {b}]");
        Console.WriteLine($"Кількість елементів: {count}");
        Console.WriteLine($"Сума елементів: {sum}");
    }

    // Завдання 2: Матриці (Сума елементів у рядках без від'ємних чисел)
    public static void Task2_MatrixSum(int[,] matrix)
    {
        Console.WriteLine($"\n--- Завдання 2 (Матриці) ---");
        int rows = matrix.GetLength(0);
        int cols = matrix.GetLength(1);

        for (int i = 0; i < rows; i++)
        {
            bool hasNegative = false;
            int rowSum = 0;

            for (int j = 0; j < cols; j++)
            {
                if (matrix[i, j] < 0)
                {
                    hasNegative = true;
                    break;
                }
                rowSum += matrix[i, j];
            }

            if (!hasNegative)
                Console.WriteLine($"Рядок {i}: сума = {rowSum}");
            else
                Console.WriteLine($"Рядок {i}: містить від'ємні числа");
        }
    }

    // Завдання 3: Рядки (Приклад: підрахунок кількості слів у рядку)
    public static void Task3_ProcessString(string text)
    {
        Console.WriteLine($"\n--- Завдання 3 (Рядки) ---");
        if (string.IsNullOrWhiteSpace(text))
        {
            Console.WriteLine("Рядок порожній.");
            return;
        }

        string[] words = text.Split(new[] { ' ', '.', ',', '!', '?' }, StringSplitOptions.RemoveEmptyEntries);
        Console.WriteLine($"Текст: {text}");
        Console.WriteLine($"Кількість слів у рядку: {words.Length}");
    }
}
