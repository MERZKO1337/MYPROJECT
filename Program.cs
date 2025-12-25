using System;

namespace ConsoleFunctionsApp
{
    class Program
    {
        static void Main()
        {
            bool exit = false;

            while (!exit)
            {
                Console.Clear();
                Console.WriteLine("Выбери задачу");
                Console.WriteLine("1. Максимум трех выражений");
                Console.WriteLine("2. Подсчет повторений числа в массиве");
                Console.WriteLine("3. Подсчет символа в строке");
                Console.WriteLine("4. Максимальный элемент и количество максимумов");
                Console.WriteLine("5. Замена диагонали матрицы на нули");
                Console.WriteLine("6. Замена отрицательных чисел на единицы");
                Console.WriteLine("7. Сумма минимальных элементов по строкам");
                Console.WriteLine("8. Переворот строки");
                Console.WriteLine("9. Добавление символов к строке");
                Console.WriteLine("10. Строка из k символов");
                Console.WriteLine("11. Сумма первых n элементов массива");
                Console.WriteLine("0. Выход");
                Console.Write("Выберите задание (0-11): ");

                if (!int.TryParse(Console.ReadLine(), out int choice))
                {
                    Console.WriteLine("Некорректный ввод! Нажмите Enter для продолжения...");
                    Console.ReadLine();
                    continue;
                }

                Console.Clear();

                switch (choice)
                {
                    case 1:
                        Task7_4();
                        break;
                    case 2:
                        Task7_9();
                        break;
                    case 3:
                        Task7_10();
                        break;
                    case 4:
                        Task7_11();
                        break;
                    case 5:
                        Task7_16();
                        break;
                    case 6:
                        Task7_17();
                        break;
                    case 7:
                        Task7_18();
                        break;
                    case 8:
                        Task7_21();
                        break;
                    case 9:
                        Task7_22();
                        break;
                    case 10:
                        Task7_23();
                        break;
                    case 11:
                        Task7_24();
                        break;
                    case 0:
                        exit = true;
                        Console.WriteLine("Выход из программы...");
                        break;
                    default:
                        Console.WriteLine("Неверный выбор! Нажмите Enter для продолжения...");
                        Console.ReadLine();
                        break;
                }

                if (!exit && choice != 0)
                {
                    Console.WriteLine("\nНажмите Enter для возврата в меню...");
                    Console.ReadLine();
                }
            }
        }

        // Максимум трех выражений
        public static void Task7_4()
        {
            
            Console.WriteLine("Вычисление максимума выражений:");
            Console.WriteLine("x = cos(a+b)^2, y = sin(a+b), z = a/b");

            Console.Write("Введите a: ");
            double a = Convert.ToDouble(Console.ReadLine());

            Console.Write("Введите b: ");
            double b = Convert.ToDouble(Console.ReadLine());

            double result = GetMaxOfExpressions(a, b);
            Console.WriteLine($"Максимум из трех выражений: {result:F4}");
        }

        public static double GetMaxOfExpressions(double a, double b)
        {
            double x = Math.Pow(Math.Cos(a + b), 2);
            double y = Math.Sin(a + b);
            double z = b != 0 ? a / b : double.MinValue;

            Console.WriteLine($"x = cos({a}+{b})^2 = {x:F4}");
            Console.WriteLine($"y = sin({a}+{b}) = {y:F4}");
            Console.WriteLine($"z = {a}/{b} = {(b != 0 ? z.ToString("F4") : "не определено")}");

            return Math.Max(Math.Max(x, y), z);
        }

        //Подсчет повторений числа в массиве
        public static void Task7_9()
        {
            

            int[] array = new int[10];
            Random rand = new Random();

            Console.WriteLine("Массив из 10 случайных чисел (1-10):");
            for (int i = 0; i < 10; i++)
            {
                array[i] = rand.Next(1, 11);
                Console.Write(array[i] + " ");
            }
            Console.WriteLine();

            Console.Write("Введите число n для поиска: ");
            int n = Convert.ToInt32(Console.ReadLine());

            int count = CountNumberInArray(array, n);
            Console.WriteLine($"Число {n} встречается в массиве {count} раз(а)");
        }

        public static int CountNumberInArray(int[] array, int number)
        {
            int count = 0;
            foreach (int num in array)
            {
                if (num == number) count++;
            }
            return count;
        }

        // Подсчет символа в строке
        public static void Task7_10()
        {
            

            Console.Write("Введите строку: ");
            string text = Console.ReadLine();

            Console.Write("Введите символ для поиска: ");
            char symbol = Console.ReadLine()[0];

            int count = CountCharInString(text, symbol);
            Console.WriteLine($"Символ '{symbol}' встречается в строке {count} раз(а)");
        }

        public static int CountCharInString(string text, char symbol)
        {
            int count = 0;
            foreach (char c in text)
            {
                if (c == symbol) count++;
            }
            return count;
        }

        //Максимальный элемент и количество максимумов
        public static void Task7_11()
        {
            

            int[] array = new int[10];
            Random rand = new Random();

            Console.WriteLine("Массив из 10 случайных чисел (1-20):");
            for (int i = 0; i < 10; i++)
            {
                array[i] = rand.Next(1, 21);
                Console.Write(array[i] + " ");
            }
            Console.WriteLine();

            int max = FindMaxElement(array);
            int maxCount = CountMaxElements(array, max);

            Console.WriteLine($"Максимальный элемент: {max}");
            Console.WriteLine($"Количество максимальных элементов: {maxCount}");
        }

        public static int FindMaxElement(int[] array)
        {
            int max = array[0];
            for (int i = 1; i < array.Length; i++)
            {
                if (array[i] > max) max = array[i];
            }
            return max;
        }

        public static int CountMaxElements(int[] array, int max)
        {
            int count = 0;
            foreach (int num in array)
            {
                if (num == max) count++;
            }
            return count;
        }

        //Замена диагонали матрицы на нули
        public static void Task7_16()
        {
            

            int[,] matrix = new int[4, 4];
            Random rand = new Random();

            Console.WriteLine("Исходная матрица 4x4:");
            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    matrix[i, j] = rand.Next(-10, 11);
                    Console.Write(matrix[i, j].ToString().PadLeft(4));
                }
                Console.WriteLine();
            }

            int[,] modifiedMatrix = ReplaceMatrixDiagonal(matrix);

            Console.WriteLine("\nМатрица после замены диагонали на нули:");
            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    Console.Write(modifiedMatrix[i, j].ToString().PadLeft(4));
                }
                Console.WriteLine();
            }
        }

        public static int[,] ReplaceMatrixDiagonal(int[,] matrix)
        {
            int size = matrix.GetLength(0);
            int[,] result = (int[,])matrix.Clone();

            for (int i = 0; i < size; i++)
            {
                result[i, i] = 0; // главная диагональ
            }

            return result;
        }

        // Замена отрицательных чисел на единицы
        public static void Task7_17()
        {
           

            int[,] matrix = new int[4, 4];
            Random rand = new Random();

            Console.WriteLine("Исходная матрица 4x4:");
            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    matrix[i, j] = rand.Next(-5, 6);
                    Console.Write(matrix[i, j].ToString().PadLeft(4));
                }
                Console.WriteLine();
            }

            int[,] modifiedMatrix = ReplaceNegativesWithOnes(matrix);

            Console.WriteLine("\nМатрица после замены отрицательных чисел на единицы:");
            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    Console.Write(modifiedMatrix[i, j].ToString().PadLeft(4));
                }
                Console.WriteLine();
            }
        }

        public static int[,] ReplaceNegativesWithOnes(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            int[,] result = (int[,])matrix.Clone();

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    if (result[i, j] < 0)
                    {
                        result[i, j] = 1;
                    }
                }
            }

            return result;
        }

        // Сумма минимальных элементов по строкам
        public static void Task7_18()
        {
           

            int[,] matrix = new int[4, 4];
            Random rand = new Random();

            Console.WriteLine("Матрица 4x4:");
            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    matrix[i, j] = rand.Next(1, 21);
                    Console.Write(matrix[i, j].ToString().PadLeft(4));
                }
                Console.WriteLine();
            }

            int sum = SumMinElementsPerRows(matrix);
            Console.WriteLine($"\nСумма минимальных элементов по строкам: {sum}");
        }

        public static int SumMinElementsPerRows(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            int totalSum = 0;

            for (int i = 0; i < rows; i++)
            {
                int min = matrix[i, 0];
                for (int j = 1; j < cols; j++)
                {
                    if (matrix[i, j] < min)
                    {
                        min = matrix[i, j];
                    }
                }
                totalSum += min;
                Console.WriteLine($"Минимальный элемент в строке {i + 1}: {min}");
            }

            return totalSum;
        }

        // Переворот строки
        public static void Task7_21()
        {
           

            Console.Write("Введите строку: ");
            string input = Console.ReadLine();

            string reversed = ReverseString(input);
            Console.WriteLine($"Перевернутая строка: {reversed}");
        }

        public static string ReverseString(string input)
        {
            char[] charArray = input.ToCharArray();
            Array.Reverse(charArray);
            return new string(charArray);
        }

        //Добавление символов к строке
        public static void Task7_22()
        {
           

            Console.Write("Введите строку: ");
            string input = Console.ReadLine();

            string modified = AddSymbolsToString(input);
            Console.WriteLine($"Результат: {modified}");
        }

        public static string AddSymbolsToString(string input)
        {
            string plusSymbols = "++++";
            string minusSymbols = "-----";
            return plusSymbols + minusSymbols + input;
        }

        //Строка из k символов
        public static void Task7_23()
        {
          

            Console.Write("Введите символ: ");
            char symbol = Console.ReadLine()[0];

            Console.Write("Введите количество повторений k: ");
            int k = Convert.ToInt32(Console.ReadLine());

            string result = CreateStringFromChar(symbol, k);
            Console.WriteLine($"Результат: {result}");
        }

        public static string CreateStringFromChar(char symbol, int k)
        {
            return new string(symbol, k);
        }

        //Сумма первых n элементов массива
        public static void Task7_24()
        {
          

            int[] array = new int[15];
            Random rand = new Random();

            Console.WriteLine("Массив из 15 случайных чисел (1-10):");
            for (int i = 0; i < 15; i++)
            {
                array[i] = rand.Next(1, 11);
                Console.Write(array[i] + " ");
            }
            Console.WriteLine();

            Console.Write("Введите количество элементов для суммирования (n <= 15): ");
            int n = Convert.ToInt32(Console.ReadLine());

            if (n > 15 || n < 1)
            {
                Console.WriteLine("Некорректное значение n!");
                return;
            }

            int sum = SumFirstNElements(array, n);
            Console.WriteLine($"Сумма первых {n} элементов: {sum}");
        }

        public static int SumFirstNElements(int[] array, int n)
        {
            int sum = 0;
            for (int i = 0; i < n; i++)
            {
                sum += array[i];
            }
            return sum;
        }
    }
}