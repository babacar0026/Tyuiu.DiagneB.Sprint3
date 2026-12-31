using System;
using Tyuiu.DiagneB.Sprint3.Task4.V7.Lib;

namespace Tyuiu.DiagneB.Sprint3.Task4.V7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.Title = "Спринт #3 | Выполнил: Диань Б. | ИБКСб-25-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #3                                                               *");
            Console.WriteLine("* Тема: Прерывание цикла                                                                    *");
            Console.WriteLine("* Задание #4 | Вариант #7");
            Console.WriteLine("* Выполнил: Диань Бабакар | ИБКСб-25-1");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("УСЛОВИЕ: " + @"Вычислить произведение значений функции y=(x/cos(x))+1.5 на отрезке [-5;5], при x=0 прервать цикл.");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("ИСХОДНЫЕ ДАННЫЕ:");
            int startValue = -5;
            int stopValue = 5;
            Console.WriteLine("start = " + startValue + ", stop = " + stopValue);
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("РЕЗУЛЬТАТ:");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine(ds.Calculate(startValue, stopValue));
            Console.ReadLine();
        }
    }
}
