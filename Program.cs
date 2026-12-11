using System;
using System.Diagnostics;

class Program
{
    static void Main(string[] args)
    {
        bool always = true;

        while (always)
        {
            Console.WriteLine("\nГЛАВНОЕ МЕНЮ");
            Console.WriteLine("1. Отгадай ответ");
            Console.WriteLine("2. Об авторе");
            Console.WriteLine("3. Сортировка массива");
            Console.WriteLine("4. Выход");

            int number = ReadInt("Ты выбрал: ", 1, 4);

            switch (number)
            {
                case 1:
                    GuessAnswer();
                    break;

                case 2:
                    AboutAuthor();
                    break;

                case 3:
                    SortArray();
                    break;

                case 4:
                    always = ExitProgram();
                    break;
            }
        }
    }

    static int ReadInt(string message, int min, int max)
    {
        int number;

        Console.Write(message);

        while (!int.TryParse(Console.ReadLine(), out number) ||
               number < min || number > max)
        {
            Console.WriteLine(
                "Ошибка! Введите целое число от " +
                min + " до " + max + ".");

            Console.Write(message);
        }

        return number;
    }

    static double ReadDouble(string message)
    {
        double number;

        Console.Write(message);

        while (!double.TryParse(Console.ReadLine(), out number) ||
               double.IsNaN(number) || double.IsInfinity(number))
        {
            Console.WriteLine("Ошибка! Введите корректное число.");
            Console.Write(message);
        }

        return number;
    }

    static void GuessAnswer()
    {
        Console.WriteLine("\nОТГАДАЙ ОТВЕТ");
        Console.WriteLine("Функция: -4 * sin^3(3a) + sqrt(b) / ln(b + 2)");

        double a = ReadDouble("Введите число a: ");

        double b;

        do
        {
            b = ReadDouble("Введите число b (b >= 0): ");

            if (b < 0)
                Console.WriteLine("Ошибка! Число b не должно быть отрицательным.");

        } while (b < 0);

        double result = Math.Round(CalculateFunction(a, b), 2);

        int attempts = 3;
        bool win = false;

        while (attempts > 0 && !win)
        {
            double guess = Math.Round(ReadDouble("Введите ответ: "), 2);
            attempts--;

            if (guess == result)
            {
                win = true;
                Console.WriteLine("Ответ верный! Вы выиграли!");
            }
            else
            {
                Console.WriteLine("Ответ неверный!");

                if (attempts > 0)
                {
                    Console.WriteLine("Осталось попыток: " + attempts);
                }
            }
        }

        if (!win)
        {
            Console.WriteLine("Вы проиграли!");
            Console.WriteLine("Правильный ответ: " + result);
        }
    }

    // Угол a задаётся в радианах
    static double CalculateFunction(double a, double b)
    {
        return -4 * Math.Pow(Math.Sin(3 * a), 3) + Math.Sqrt(b) / Math.Log(b + 2);
    }

    static void AboutAuthor()
    {
        Console.WriteLine("\nОБ АВТОРЕ");
        Console.WriteLine("ФИО: Картазаев Владислав Александрович");
        Console.WriteLine("Группа: 6106-090301D");
    }

    static void SortArray()
    {
        Console.WriteLine("\nГНОМЬЯ СОРТИРОВКА");

        int n = ReadInt("Введите длину массива (от 1 до 100000): ", 1, 100000);

        int[] original = CreateArray(n);

        Console.WriteLine("\nИсходный массив:");
        PrintArray(original);

        // Первый холостой запуск, чтобы компиляция не попала в замер
        GnomeSort(CreateArray(10));

        Stopwatch stopwatch = Stopwatch.StartNew();
        int[] sorted = GnomeSort(original);
        stopwatch.Stop();

        Console.WriteLine("\nОтсортированный массив:");
        PrintArray(sorted);
        Console.WriteLine("Время: " + stopwatch.Elapsed.TotalMilliseconds + " мс");

        Console.WriteLine("\nВозвращение в главное меню.");
    }

    static int[] CreateArray(int n)
    {
        int[] array = new int[n];
        Random random = new Random();

        for (int i = 0; i < array.Length; i++)
        {
            array[i] = random.Next(-100, 101);
        }

        return array;
    }

    static int[] CopyArray(int[] array)
    {
        int[] copy = new int[array.Length];

        for (int i = 0; i < array.Length; i++)
        {
            copy[i] = array[i];
        }

        return copy;
    }

    static void PrintArray(int[] array)
    {
        if (array.Length > 10)
        {
            Console.WriteLine("Массив слишком большой для вывода.");
            return;
        }

        for (int i = 0; i < array.Length; i++)
        {
            Console.Write(array[i] + " ");
        }

        Console.WriteLine();
    }

    static int[] GnomeSort(int[] array)
    {
        int[] sortedArray = CopyArray(array);
        int index = 0;

        while (index < sortedArray.Length)
        {
            if (index == 0 || sortedArray[index] >= sortedArray[index - 1])
            {
                index++;
            }
            else
            {
                int temp = sortedArray[index];
                sortedArray[index] = sortedArray[index - 1];
                sortedArray[index - 1] = temp;

                index--;
            }
        }

        return sortedArray;
    }

    static bool ExitProgram()
    {
        string answer = "";

        while (answer != "д" && answer != "н")
        {
            Console.Write("Вы действительно хотите выйти? (д/н): ");

            answer = (Console.ReadLine() ?? "").Trim().ToLower();

            if (answer != "д" && answer != "н")
            {
                Console.WriteLine("Ошибка! Введите «д» или «н».");
            }
        }

        if (answer == "д")
        {
            Console.WriteLine("Выход из программы.");
            return false;
        }

        Console.WriteLine("Возвращение в меню.");
        return true;
    }
}
