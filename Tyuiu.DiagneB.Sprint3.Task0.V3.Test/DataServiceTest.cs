using System;
using System.IO;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.DiagneB.Sprint3.Task0.V3.Lib;

namespace Tyuiu.DiagneB.Sprint3.Task0.V3.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidDataServiceTest()
        {
            DataService ds = new DataService();

            double wait0 = 0.353;
            Assert.AreEqual(wait0, ds.GetSumSeries(1, 10), 0.000001);
            double wait1 = 0.438;
            Assert.AreEqual(wait1, ds.GetSumSeries(1, 2), 0.000001);
        }
    }
}
