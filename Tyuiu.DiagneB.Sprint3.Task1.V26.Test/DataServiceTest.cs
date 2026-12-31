using System;
using System.IO;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.DiagneB.Sprint3.Task1.V26.Lib;

namespace Tyuiu.DiagneB.Sprint3.Task1.V26.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidDataServiceTest()
        {
            DataService ds = new DataService();

            double wait0 = 1.5;
            Assert.AreEqual(wait0, ds.GetSumSeries(5, 1, 8), 0.000001);
            double wait1 = 4.5;
            Assert.AreEqual(wait1, ds.GetSumSeries(3, 1, 8), 0.000001);
        }
    }
}
