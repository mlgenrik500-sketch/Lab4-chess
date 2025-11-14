using System;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConsoleApp2LAB_3_;

namespace Lab4_CHESSisALLaBout
{
    class Program
    {
        private static bool isRunning = true;
        private const double Epsilon = 0.01;
        private const double ThreeQuartersPi = (3 * Math.PI) / 4;
        static void Main(string[] args)
        {
            while (isRunning)
            {
                Console.WriteLine("Меню");
                Console.WriteLine("1.Угадай число");
                Console.WriteLine("2.Автор");
                Console.WriteLine("3.Сортировка массива");
                Console.WriteLine("4.Шахматы");
                Console.WriteLine("5.Выход");
                Console.WriteLine("Ваш выбор:");

                string input = Console.ReadLine();

                switch (input)
                {
                    case "1":
                        Game();
                        break;
                    case "2":
                        AboutAuthor();
                        break;
                    case "3":
                        SortArray();
                        break;
                    case "4":
                        StartNewChessGame();
                        break;
                    case "5":
                        ConfirmExit();
                        break;
                    default:
                        Console.Clear();
                        Console.WriteLine("Неправильный ввод,попробуйте еще раз");
                        break;

                }
            }

        }
        private static void StartNewChessGame()
        {
            Console.Clear();

            try
            {
                ChessGame game = new ChessGame();
                System.Threading.Thread.Sleep(1000);
                Console.WriteLine("Игра начинается!");
                System.Threading.Thread.Sleep(1000);
                game.Start();
            }
            catch (Exception ex)
            {
                Console.WriteLine($" Произошла ошибка: {ex.Message}");
                Console.ReadKey();
            }
        }

        static void SortArray()
        {
            int length = InputArrayLengths();
            int[] array = CreateArray(length);
            int[] gnomeArray = CopyArray(array);
            int[] shakerArray = CopyArray(array);

            Stopwatch gnomeTimer = Stopwatch.StartNew();
            gnomeArray = GnomeSort(gnomeArray);
            gnomeTimer.Stop();
            var gnomeTime = gnomeTimer.Elapsed.Milliseconds;

            Stopwatch shakerTimer = Stopwatch.StartNew();
            shakerArray = ShakerSort(shakerArray);
            shakerTimer.Stop();
            var shakerTime = shakerTimer.Elapsed.Milliseconds;

            Console.Clear();
            OutputArray("массив: ", array);
            OutputArray("отсортированный массив: ", shakerArray);
            if (gnomeTime < shakerTime)
            {
                Console.WriteLine("\nГномья сортировка была быстрее сортировки перемешиванием на " + (shakerTime - gnomeTime) + " мс");
            }
            else if (shakerTime < gnomeTime)
            {
                Console.WriteLine("\nСортировка перемешиванием была быстрее гномьей сортировки на " + (gnomeTime - shakerTime) + " мс");
            }
            else
            {
                Console.WriteLine("\nГномья сортировка и сортировка перемешиванием заняли одинаковое время: " + gnomeTime + " мс");
            }
        }


        static int InputArrayLengths()
        {
            int size = (int)ValidInput("введите размер массива(от 1 до 100): ", val => val == (int)val && val > 0 && val <= 100);
            return size;
        }

        static int[] CreateArray(int length)
        {
            int[] array = new int[length];
            Random rand = new Random();
            for (int i = 0; i < length; i++)
            {
                array[i] = rand.Next(1, 100);
            }
            return array;
        }


        static int[] CopyArray(int[] array)
        {
            int length = array.Length;
            int[] newArray = new int[length];
            Array.Copy(array, newArray, array.Length);
            return newArray;
        }


        static void OutputArray(string input, int[] array)
        {
            int length = array.Length;

            if (length > 10)
            {
                Console.WriteLine(input + "(длина массива больше 10!)");
            }
            else
            {
                Console.Write(input + "{ ");

                for (int i = 0; i < length; i++)
                {
                    if (i != length - 1)
                    {
                        Console.Write(array[i] + ", ");
                    }
                    else
                    {
                        Console.Write(array[i] + " }\n");
                    }
                }
            }
        }


        static int[] GnomeSort(int[] array)
        {
            int i = 0;
            int back = 0;

            while (i < array.Length)
            {
                if (i == 0 || array[i] > array[i - 1])
                {
                    i++;
                }
                else
                {
                    back = array[i];
                    array[i] = array[i - 1];
                    array[i - 1] = back;
                    i--;
                }
            }
            return array;
        }


        static int[] ShakerSort(int[] array)
        {
            bool flag = true;
            int start = 0; 
            int end = array.Length;

            while (flag)
            {
                flag = false;

                for (int i = start; i < end - 1; ++i)
                {
                    if (array[i] > array[i + 1])
                    {
                        int back = array[i];
                        array[i] = array[i + 1];
                        array[i + 1] = back;
                        flag = true;
                    }
                }
                
                if (!flag)
                {
                    break;
                }

                flag = false;
                end--;

                for (int i = end - 1; i >= start; --i)
                {
                    if (array[i] > array[i+1])
                    {
                        int back = array[i];
                        array[i] = array[i + 1];
                        array[i + 1] = back;
                        flag = true;
                    }
                }
                start++;
            }
            return array;
        }
        
        
        static double Calculate(double a, double b)
        {
            double firstTerm = Math.Pow(Math.Sin(ThreeQuartersPi + a / 3), 2);
            double cosB = Math.Cos(b);

            double secondTerm = Math.Sqrt(Math.Abs(cosB));

            return firstTerm + secondTerm;
        }
        
        static void Game()
        {
            Console.Clear();

            double a = GetNumber("Введите a: ");
            double b = GetNumber("Введите b: ");

            double correctAnswer = Calculate(a, b);

            if (double.IsNaN(correctAnswer) || double.IsInfinity(correctAnswer))
            {
                Console.WriteLine("Ошибка вычисления. Результат не определен.");
                Console.WriteLine("Нажмите любую клавишу для продолжения");
                Console.ReadKey();
                return;
            }

            correctAnswer = Math.Round(correctAnswer, 2);
            Console.WriteLine("a = " + a + ", b = " + b);
            Console.WriteLine("У вас 3 попытки!");

            bool isCorrect = false;
            int attemptsLeft = 3;
            bool gameCompleted = false;

            while (attemptsLeft > 0 && !gameCompleted)
            {
                double userAnswer = GetNumber("Ваш ответ (осталось " + attemptsLeft + " попыток): ");

                if (Math.Abs(userAnswer - correctAnswer) < Epsilon)
                {
                    Console.WriteLine("Верно!");
                    isCorrect = true;
                    gameCompleted = true;
                }
                else if (attemptsLeft > 1)
                {
                    Console.WriteLine("Неверно, попробуйте еще раз");
                }

                attemptsLeft = attemptsLeft - 1;
            }

            if (!isCorrect)
            {
                Console.WriteLine("Неверно! Правильный ответ: " + correctAnswer.ToString("F2"));
            }

            Console.WriteLine("Нажмите любую клавишу для продолжения");
            Console.ReadKey();
            Console.Clear();
        }

        
        static double GetNumber(string message)
        {
            bool validInput = false;
            double result = 0;

            while (!validInput)
            {
                Console.Write(message);
                string input = Console.ReadLine();

                if (double.TryParse(input, out result))
                {
                    if (!double.IsInfinity(result))
                    {
                        validInput = true;
                    }
                    else
                    {
                        Console.WriteLine("Ошибка: введите корректное число");
                    }
                }
                else
                {
                    Console.WriteLine("Ошибка: введите корректное число");
                }
            }

            return result;
        }


        static double ValidInput(string input, Func<double, bool> validation = null)
        {
            while (true)
            {
                Console.Write(input);

                string userInput = Console.ReadLine();
                if (double.TryParse(userInput, out double inputValue))
                {
                    if (validation == null || validation(inputValue))
                    {
                        return inputValue;
                    }
                }

                Console.WriteLine("(неверный ввод)\n");
            }
        }


        static void AboutAuthor()
        {
            Console.Clear();
            Console.WriteLine("Налбандян Генрик");
            Console.WriteLine("6105-090301D группа, 7 вариант");
            Console.WriteLine("Нажмите Enter, чтобы вернуться в меню");
            Console.ReadLine();
            Console.Clear();
        }

        
        static void ConfirmExit()
        {
            bool exitConfirmed = false;
            bool validInput = false;

            while (!validInput)
            {
                Console.Write("Выйти? (д/н): ");
                string input = Console.ReadLine();

                string answer;

                if (input != null)
                {
                    answer = input.ToLower();
                }
                else
                {
                    answer = "";
                }


                if (answer == "д")
                {
                    isRunning = false;
                    exitConfirmed = true;
                    validInput = true;
                }
                else if (answer == "н")
                {
                    Console.Clear();
                    validInput = true;
                }
                else
                {
                    Console.Clear();
                    Console.WriteLine("Некорректный ввод. Введите 'д' или 'н'");
                }
            }
        }
    }
}

