using System;
using Tyuiu.DiagneB.Sprint3.Task1.V26.Lib;

namespace Tyuiu.DiagneB.Sprint3.Task1.V26
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.Title = "Спринт #3 | Выполнил: Диань Б. | ИБКСб-25-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #3                                                               *");
            Console.WriteLine("* Тема: Цикл while                                                                           *");
            Console.WriteLine("* Задание #1 | Вариант #26");
            Console.WriteLine("* Выполнил: Диань Бабакар | ИБКСб-25-1");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("УСЛОВИЕ: " + @"Используя цикл while, вычислить сумму ряда (6/value^k)^2 при n=5.");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("ИСХОДНЫЕ ДАННЫЕ:");
            int value = 5;
            int startValue = 1;
            int stopValue = 8;
            Console.WriteLine("value = " + value);
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("РЕЗУЛЬТАТ:");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine(ds.GetSumSeries(value, startValue, stopValue));
            Console.ReadLine();
        }
    }
}
