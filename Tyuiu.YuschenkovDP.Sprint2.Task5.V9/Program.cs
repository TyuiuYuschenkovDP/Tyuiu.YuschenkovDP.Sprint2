using System;
using Tyuiu.YuschenkovDP.Sprint2.Task5.V9.Lib;

namespace Tyuiu.YuschenkovDP.Sprint2.Task5.V9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #2 | Выполнил: Ющенков Д. П. | АСОИУб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #2                                                               *");
            Console.WriteLine("* Тема: Оператор switch                                                   *");
            Console.WriteLine("* Задание #5                                                              *");
            Console.WriteLine("* Вариант #9                                                              *");
            Console.WriteLine("* Выполнил: Ющенков Д. П. | АСОИУб-26-1                                   *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Дата некоторого дня характеризуется двумя натуральными числами: m         *");
            Console.WriteLine("* (порядковый номер месяца) и n (число). По заданным n и m определить дату *");
            Console.WriteLine("* следующего дня (принять, что n и m не характеризуют 31 декабря).        *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            Console.Write("Введите номер месяца m: ");
            int m = Convert.ToInt32(Console.ReadLine());

            Console.Write("Введите число n: ");
            int n = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            string res = ds.FindDateOfNextDay(m, n);
            Console.WriteLine($"Дата следующего дня: {res}");

            Console.ReadKey();
        }
    }
}