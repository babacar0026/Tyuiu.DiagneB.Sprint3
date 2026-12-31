using System;
using System.IO;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.DiagneB.Sprint3.Task2.V10.Lib;

namespace Tyuiu.DiagneB.Sprint3.Task2.V10.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidDataServiceTest()
        {
            DataService ds = new DataService();

            double wait0 = 7.5;
            Assert.AreEqual(wait0, ds.GetMultiplySeries(1, 1, 13), 0.000001);
            double wait1 = 89.375;
            Assert.AreEqual(wait1, ds.GetMultiplySeries(2, 1, 3), 0.000001);
        }
    }
}
