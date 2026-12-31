using System;
using Tyuiu.DiagneB.Sprint3.Task0.V3.Lib;

namespace Tyuiu.DiagneB.Sprint3.Task0.V3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.Title = "Спринт #3 | Выполнил: Диань Б. | ИБКСб-25-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #3                                                               *");
            Console.WriteLine("* Тема: Цикл for                                                                            *");
            Console.WriteLine("* Задание #0 | Вариант #3");
            Console.WriteLine("* Выполнил: Диань Бабакар | ИБКСб-25-1");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("УСЛОВИЕ: " + @"Используя цикл for, вычислить сумму ряда sin(i)*0.5^2.");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("ИСХОДНЫЕ ДАННЫЕ:");
            int startValue = 1;
            int stopValue = 10;
            Console.WriteLine("start = " + startValue + ", stop = " + stopValue);
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("РЕЗУЛЬТАТ:");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine(ds.GetSumSeries(startValue, stopValue));
            Console.ReadLine();
        }
    }
}
