//***********************************************************************
//* Практическая работа № 10                                            *
//* Выполнил: Старосоцкий Е.А., группа 2ИСП                             *
//* Задание: составить программу работы алгоритма с одномерным массивом *
//***********************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PR_9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool error;
            int n = 15, M,counter=0;
            int[] A = new int[n];
            string v3;
            Console.BackgroundColor = ConsoleColor.Blue;
            Console.ForegroundColor = ConsoleColor.Gray;
            while (true)
            {
                try
                {
                    Console.Clear();
                    Console.WriteLine("Здраствуйте!");
                    Console.Write("Введите натуральное число M, с которым будут сравниваться элементы массива: ");
                    error = Int32.TryParse(Console.ReadLine(), out M);
                    while (true)
                    {
                        if (!error)
                        {

                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Введено неверное значение!");
                            Console.ForegroundColor = ConsoleColor.Gray;
                            Console.Write("Повторите ввод целого числа: ");
                            error = Int32.TryParse(Console.ReadLine(), out M);
                        }
                        else break;
                    }
                    Console.WriteLine("Заполните числами массив A");
                    for (int i = 0; i < n; i++)
                    {
                        error = false;
                        Console.Write($"Введите {i+1} элемент массива: ");
                        string element = Console.ReadLine();
                        error = int.TryParse(element, out A[i]);
                        if (!error)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Неверное значение! введите другое число.");
                            Console.ForegroundColor = ConsoleColor.Gray;
                            i--;
                        }
                    }
                    for (int i = 0; i < n; i++)
                    {
                        if (A[i] > 0 && A[i]<M)
                        {
                            counter ++;
                        }
                    }
                    Console.WriteLine($"Количество положительных чисел меньше введеной M({M}): {counter}");
                        Console.Write("Хотите ли вы закрыть программу?(Выберите Да или Нет): ");
                    v3 = Convert.ToString(Console.ReadLine());
                    for (int a = 1; a <= 1; a++)
                    {
                        if (v3 != "Нет" & v3 != "нет" & v3 != "Да" & v3 != "да")
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Введено невеное значение!");
                            Console.ForegroundColor = ConsoleColor.Gray;
                            Console.Write("Введите Да или Нет: ");
                            v3 = Console.ReadLine();
                            a--;
                        }
                        else if (v3 == "Нет" || v3 == "нет" || v3 == "Да" || v3 == "да")
                        {
                            break;
                        }
                    }
                        if (v3 == "Нет" || v3 == "нет")
                            Console.WriteLine("Запускаю программу с начала");
                        else if (v3 == "Да" || v3 == "да")
                        {
                            Console.WriteLine("Закрываю программу...");
                            break;
                        }
                }
                catch (FormatException fex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Что-то пошло не так! {fex.Message}");
                    Console.ForegroundColor = ConsoleColor.Gray;
                }
                catch (OverflowException oflex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Что-то пошло не так! {oflex.Message}");
                    Console.ForegroundColor = ConsoleColor.Gray;
                }
                catch (IndexOutOfRangeException ioorex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Что-то пошло не так! {ioorex.Message}");
                    Console.ForegroundColor = ConsoleColor.Gray;
                }
                catch (InsufficientExecutionStackException iesex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Что-то пошло не так! {iesex.Message}");
                    Console.ForegroundColor = ConsoleColor.Gray;
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Что-то пошло не так! {ex.Message}");
                    Console.ForegroundColor = ConsoleColor.Gray;
                }
                Console.ReadKey();
            }
        }
    }
}