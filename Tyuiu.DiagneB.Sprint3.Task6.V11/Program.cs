using System;
using Tyuiu.DiagneB.Sprint3.Task6.V11.Lib;

namespace Tyuiu.DiagneB.Sprint3.Task6.V11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.Title = "Спринт #3 | Выполнил: Диань Б. | ИБКСб-25-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #3                                                               *");
            Console.WriteLine("* Тема: Вложенные циклы                                                                      *");
            Console.WriteLine("* Задание #6 | Вариант #11");
            Console.WriteLine("* Выполнил: Диань Бабакар | ИБКСб-25-1");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("УСЛОВИЕ: " + @"Найти среди целых чисел отрезка [10, 19] количество всех делителей больше 10.");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("ИСХОДНЫЕ ДАННЫЕ:");
            int startValue = 10;
            int stopValue = 19;
            Console.WriteLine("start = " + startValue + ", stop = " + stopValue);
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("РЕЗУЛЬТАТ:");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine(ds.GetSumTheDivisors(startValue, stopValue));
            Console.ReadLine();
        }
    }
}
