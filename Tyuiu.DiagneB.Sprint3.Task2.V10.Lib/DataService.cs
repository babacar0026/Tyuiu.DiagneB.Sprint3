using System;
using System.IO;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using tyuiu.cources.programming.interfaces.Sprint3;

namespace Tyuiu.DiagneB.Sprint3.Task2.V10.Lib
{
    public class DataService : ISprint3Task2V10
    {
        public double GetMultiplySeries(int value, int startValue, int stopValue)
        {
            double p = 1.0;
            int k = startValue;
            do
            {
                p *= Math.Pow(value, k) + 1.0 / (k + 1);
                k++;
            }
            while (k <= stopValue);
            return Math.Round(p, 3);
        }
    }
}
