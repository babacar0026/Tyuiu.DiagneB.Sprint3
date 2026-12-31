using System;
using Tyuiu.DiagneB.Sprint3.Task7.V28.Lib;

namespace Tyuiu.DiagneB.Sprint3.Task7.V28
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.Title = "Спринт #3 | Выполнил: Диань Б. | ИБКСб-25-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #3                                                               *");
            Console.WriteLine("* Тема: Массивы                                                                               *");
            Console.WriteLine("* Задание #7 | Вариант #28");
            Console.WriteLine("* Выполнил: Диань Бабакар | ИБКСб-25-1");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("УСЛОВИЕ: " + @"Вычислить массив значений функции на отрезке [-5;5], округлить до 2 знаков.");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("ИСХОДНЫЕ ДАННЫЕ:");
            int startValue = -5;
            int stopValue = 5;
            Console.WriteLine("start = " + startValue + ", stop = " + stopValue);
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("РЕЗУЛЬТАТ:");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine(string.Join(", ", ds.GetMassFunction(startValue, stopValue)));
            Console.ReadLine();
        }
    }
}
