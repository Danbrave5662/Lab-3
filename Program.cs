using System;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("Оберіть режим роботи:");
        Console.WriteLine("1 - Повне ручне введення (всі завдання)");
        Console.WriteLine("2 - Запустити автоматичний тест (для звіту)");
        Console.Write("\nВаш вибір: ");

        string choice = Console.ReadLine();
        Console.WriteLine();

        if (choice == "1")
        {
            // 1. Факультет
            Console.WriteLine("=== Введення даних Факультету ===");
            Faculty userFaculty = new Faculty();
            userFaculty.Input();
            userFaculty.Print();
            userFaculty.AdjustDepartments();
            userFaculty.WriteToFile("user_faculty.txt");

            // 2. Кафедра
            Console.WriteLine("\n=== Введення даних Кафедри ===");
            Department userDept = new Department();
            userDept.Input();
            userDept.Print();
            userDept.CalculateWorkload();
            userDept.WriteToFile("user_dept.txt");

            // 3. Філія
            Console.WriteLine("\n=== Введення даних Філії ===");
            Console.Write("Назва ІТ-компанії: ");
            string compName = Console.ReadLine();
            Department.BranchChair userBranch = new Department.BranchChair(compName, 10.0, 100000m);
            Console.Write("Введіть фактичний результат KPI (Факт): ");
            double fact = double.Parse(Console.ReadLine());
            Console.Write("Введіть базовий рівень KPI (База): ");
            double baseVal = double.Parse(Console.ReadLine());
            Console.Write("Введіть планову норму KPI (Норма): ");
            double norm = double.Parse(Console.ReadLine());
            userBranch.ImproveQuality(fact, baseVal, norm);
            userBranch.OptimizeCosts();

            // 4. Завдання варіанту 4
            Console.WriteLine("\n=== Введення даних для Завдань (Варіант 4) ===");
            Console.WriteLine("--- Завдання 1 (Масиви) ---");
            Console.Write("Введіть розмір масиву: ");
            int size = int.Parse(Console.ReadLine());
            double[] userArr = new double[size];
            for (int i = 0; i < size; i++)
            {
                Console.Write($"Елемент [{i}]: ");
                userArr[i] = double.Parse(Console.ReadLine());
            }
            Console.Write("Введіть початок діапазону a: ");
            double a = double.Parse(Console.ReadLine());
            Console.Write("Введіть кінець діапазону b: ");
            double b = double.Parse(Console.ReadLine());
            CompanyProject.Task1_ArrayRange(userArr, a, b);

            Console.WriteLine("\n--- Завдання 2 (Матриці) ---");
            Console.Write("Введіть кількість рядків матриці: ");
            int rows = int.Parse(Console.ReadLine());
            Console.Write("Введіть кількість стовпців матриці: ");
            int cols = int.Parse(Console.ReadLine());
            int[,] userMatrix = new int[rows, cols];
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    Console.Write($"Матриця [{i},{j}]: ");
                    userMatrix[i, j] = int.Parse(Console.ReadLine());
                }
            }
            CompanyProject.Task2_MatrixSum(userMatrix);

            Console.WriteLine("\n--- Завдання 3 (Рядки) ---");
            Console.Write("Введіть текст для підрахунку слів: ");
            string userText = Console.ReadLine();
            CompanyProject.Task3_ProcessString(userText);
        }
        else
        {
            RunAutoTest();
        }

        Console.WriteLine("\nРоботу завершено. Натисніть Enter для виходу.");
        Console.ReadLine();
    }

    static void RunAutoTest()
    {
        Console.WriteLine("=== ЗАПУСК АВТОМАТИЧНОГО ТЕСТУВАННЯ ===");

        Faculty faculty = new Faculty("ФІТ", 5, 5, 1200);
        faculty.Print();
        faculty.AdjustDepartments();
        faculty.WriteToFile("faculty_data.txt");
        Console.WriteLine();

        Department dept = new Department("Програмна інженерія", 15, 200, 20, 8500);
        dept.Print();
        dept.CalculateWorkload();
        dept.WriteToFile("department_data.txt");
        Console.WriteLine();

        Department.BranchChair branch = new Department.BranchChair("GlobalLogic", 9.5, 500000m);
        branch.ImproveQuality(80, 50, 85);
        branch.OptimizeCosts();
        Console.WriteLine();

        // Виклик методів без дублювання тексту
        double[] testArr = { 1.5, 10.0, 5.2, 20.0, 0.5 };
        CompanyProject.Task1_ArrayRange(testArr, 1.0, 10.0);
        Console.WriteLine();

        int[,] testMatrix = { { 1, 2, 3 }, { 4, -1, 5 }, { 10, 20, 30 } };
        CompanyProject.Task2_MatrixSum(testMatrix);
        Console.WriteLine();

        CompanyProject.Task3_ProcessString("Привіт, як справи? Це лабораторна робота.");
    }
}