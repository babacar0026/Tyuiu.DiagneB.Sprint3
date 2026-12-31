using System;
using Tyuiu.DiagneB.Sprint3.Task3.V22.Lib;

namespace Tyuiu.DiagneB.Sprint3.Task3.V22
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.Title = "Спринт #3 | Выполнил: Диань Б. | ИБКСб-25-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #3                                                               *");
            Console.WriteLine("* Тема: Цикл foreach                                                                        *");
            Console.WriteLine("* Задание #3 | Вариант #22");
            Console.WriteLine("* Выполнил: Диань Бабакар | ИБКСб-25-1");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("УСЛОВИЕ: " + @"Используя цикл foreach, подсчитать максимальное количество подряд идущих букв b в строке.");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("ИСХОДНЫЕ ДАННЫЕ:");
            string value = "tbtbbb dsfbg bbg";
            char item = 'b';
            Console.WriteLine(value);
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("РЕЗУЛЬТАТ:");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine(ds.GetMaxCharCount(value, item));
            Console.ReadLine();
        }
    }
}
