using System;
using System.Diagnostics;
namespace lab3
{
    class Program
    {
        static void Main()
        {
            bool exit = false;
            while (!exit)
            {
                switch (switchParse())
                {
                    case 1:
                        caseGame();
                        break;
                    case 2:
                        caseName();
                        break;
                    case 3:
                        caseSortMass();
                        break;
                    case 4:
                        exit = caseLeave();
                        break;
                }
            }
            Console.WriteLine("Программа завершена. Нажмите любую клавишу...");
        }

        static void caseGame() //case1
        {
            double a = aParse();
            double b = bParse();
            double res = result(a,b);
            logicGame(res);
        } 

        static void caseName() //case2
        {
            Console.WriteLine("Музырев Роман Константинович 6106-09.03.01D");
        }

        static void caseSortMass()  //case3
        {
            int[] arr1 = inicializationMass();
            int[] arr2 = copyMass(arr1);

            Console.WriteLine("Исходный массив:");
            printArr(arr1);

            Stopwatch sw1 = Stopwatch.StartNew();
            arr1 = gnomSort(arr1);
            sw1.Stop();

            Console.WriteLine("\nМассив после гномьей сортировки:");
            printArr(arr1);
            Console.WriteLine($"Время гномьей сортировки: {sw1.Elapsed.TotalMilliseconds} мс");

            Stopwatch sw2 = Stopwatch.StartNew();
            //int[] testArr = new int[] { -1, 10, 14, 15, 9, -25 };
            arr2 = insertSort(arr2); 
            sw2.Stop();

            Console.WriteLine("\nМассив после сортировки вставками:");
            printArr(arr2);
            Console.WriteLine($"Впемя сортировки вставками: {sw2.Elapsed.TotalMilliseconds} мс");

        }

        static bool caseLeave()  //case4
        {

            bool leave = false;
            bool otvet = false;
            while (!otvet)
            {
                Console.WriteLine("Вы желаете выйти из программы?");
                string ans = Console.ReadLine();
                if (ans == "д")
                {
                    leave = true;
                    otvet = true;
                }
                else if (ans == "н")
                {
                    leave = false;
                    otvet = true;
                }
                else
                {
                    Console.WriteLine("Введите д или н");
                }
            }
            return leave;
        } 

        static int switchParse() //ввод и контроль ввода в меню
        {
            Console.WriteLine("Выберите действие\n1. Отгадай ответ\n2. Об авторе \n3. Сортировка массива\n4. Выход");
            int num;
            bool parse = int.TryParse(Console.ReadLine(), out num);
            while (!parse || num < 1 || num > 4)
            {
                if (!parse)
                    Console.WriteLine("Введите число");
                else
                    Console.WriteLine("Введите число от 1 до 4");

                parse = int.TryParse(Console.ReadLine(), out num);
            }
            return num;
        }  

        static double aParse()  //проверка числа а
        {
            double a = 0;
            bool agood = false;
            while (!agood)
            {
                Console.WriteLine("Введите число a");
                bool aParse = double.TryParse(Console.ReadLine(), out a);
                if (!aParse)
                {
                    Console.WriteLine("Ошибка! Введите число");
                }
                else
                {
                    double cos2a = Math.Cos(2 * a);
                    if (cos2a > 0)
                        agood = true;
                    else
                        Console.WriteLine("Ошибка!");
                }
            }
            return a;
        }

        static double bParse()  //проверка числа б
        {
            double b = 0;
            bool bgood = false;
            while (!bgood)
            {
                Console.WriteLine("Введите число b");
                bool bParse = double.TryParse(Console.ReadLine(), out b);
                if (!bParse)
                {
                    Console.WriteLine("Ошибка! Введите число");
                }
                else
                {
                    if (b > 0)
                        bgood = true;
                    else Console.WriteLine("Ошибка!");
                }
            }
            return b;
        }

        static double result(double a, double b)  //вычисление функции
        {
            double res = Math.Round(Math.Pow(Math.Sin(Math.Log(b, 5) / Math.Sqrt(Math.Cos(2 * a))), 2), 2);

            return res;
        }

        static void logicGame(double res) //логика игры угадайка
        {
            Console.WriteLine("Угадайте ответ");

            int attempts = 3;
            bool win = false;

            while (attempts > 0 && !win)
            {
                double user;
                bool userParse = double.TryParse(Console.ReadLine(), out user);
                if (!userParse)
                {
                    Console.WriteLine("Ошибка! Введите число");
                }
                else
                {
                    user = Math.Round(user, 2);
                    if (user == res)
                    {
                        Console.WriteLine("Вы выиграли!");
                        win = true;
                    }
                    else
                    {
                        attempts--;
                        Console.WriteLine($"Неверно, осталось {attempts} попыток");
                    }
                }
            }
            if (!win)
                Console.WriteLine($"Вы проиграли(\nПравильный ответ: {res}");
        }

        static int lengthMass()  //логика по вводу длины массива
        {
            int n = 0;
            bool nParse = false;
            while (!nParse || n <= 0)
            {
                Console.WriteLine("Введите размер массива:");
                nParse = int.TryParse(Console.ReadLine(), out n);
                if (!nParse)
                {
                    Console.WriteLine("Ошибка! Введите число");
                }
                else if (n <= 0)
                {
                    Console.WriteLine("Ошибка! Введите n > 0");
                }
            }
            return n;
        }

        static int[] inicializationMass()  //логика по инициализации массива
        {
            int n = lengthMass();
            return createArr(n);
        }

        static int[] createArr(int n)  //логика по созданию массива
        {
            Random rnd = new Random();
            int[] arr1 = new int[n];
            for (int i = 0; i < n; i++)
            {
                arr1[i] = rnd.Next(-100, 100);
            }
            return arr1;
        }

        static int[] copyMass(int[] arr1)  //логика по созданию копии массива
        {
            int[] arr2 = new int[arr1.Length];
            for (int i = 0; i < arr1.Length; i++)
            {
                arr2[i] = arr1[i];
            }
            return arr2;
        }

        static void printArr(int[] arr)  //логика по выводу массива на экран
        {
            if (arr.Length > 10)
            {
                Console.WriteLine("Массивы не могут быть выведены на экран, так как длина массива больше 10");
                return;
            }
            for (int i = 0; i < arr.Length; i++)
            {
                Console.Write(arr[i] + " ");
            }
            Console.WriteLine();
        }

        static int[] gnomSort(int[] arr)  //логика гномьей сортировки
        {
            int i = 1;
            int j = 2;
            while (i < arr.Length)
            {
                if (arr[i-1] <= arr[i])
                {
                    i = j;
                    j++;
                }
                else
                {
                    int t = arr[i - 1];
                    arr[i - 1] = arr[i];
                    arr[i] = t;
                    i--;
                    if (i == 0)
                    {
                        i = j;
                        j++;
                    }
                }
            }
            return arr;
        }

        static int[] insertSort(int[] arr)  //логика сортировки вставками
        {
            for (int i = 0; i < arr.Length; i++)
            {
                int t = arr[i];
                int j = i - 1;

                while (j >= 0 && arr[j] > t)
                {
                    arr[j + 1] = arr[j];
                    j--;
                }
                arr[j + 1] = t;
            }
            return arr;
        }
    }
}
