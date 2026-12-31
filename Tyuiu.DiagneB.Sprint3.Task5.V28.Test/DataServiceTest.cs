using System;
using System.IO;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.DiagneB.Sprint3.Task5.V28.Lib;

namespace Tyuiu.DiagneB.Sprint3.Task5.V28.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidDataServiceTest()
        {
            DataService ds = new DataService();

            double wait0 = -1032.182;
            Assert.AreEqual(wait0, ds.GetSumSumSeries(2, 1, 1, 3, 12), 0.000001);
        }
    }
}
