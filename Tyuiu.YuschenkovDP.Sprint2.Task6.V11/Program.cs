using System;
using Tyuiu.YuschenkovDP.Sprint2.Task6.V11.Lib;

namespace Tyuiu.YuschenkovDP.Sprint2.Task6.V11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #2 | Выполнил: Ющенков Д. П. | АСОИУб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #2                                                               *");
            Console.WriteLine("* Тема: Получение результата из switch                                    *");
            Console.WriteLine("* Задание #6                                                              *");
            Console.WriteLine("* Вариант #11                                                             *");
            Console.WriteLine("* Выполнил: Ющенков Д. П. | АСОИУб-26-1                                   *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Дата некоторого дня характеризуется тремя натуральными числами: g (год),  *");
            Console.WriteLine("* m (порядковый номер месяца) и n (число). По заданным g, n и m определить *");
            Console.WriteLine("* дату следующего дня. Заданный год не является високосным.                *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            Console.Write("Введите год g: ");
            int g = Convert.ToInt32(Console.ReadLine());

            Console.Write("Введите номер месяца m: ");
            int m = Convert.ToInt32(Console.ReadLine());

            Console.Write("Введите число n: ");
            int n = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            string res = ds.FindDateOfNextDay(g, m, n);
            Console.WriteLine($"Дата следующего дня: {res}");

            Console.ReadKey();
        }
    }
}
