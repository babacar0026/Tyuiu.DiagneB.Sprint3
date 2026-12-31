using System;
using System.IO;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.DiagneB.Sprint3.Task4.V7.Lib;

namespace Tyuiu.DiagneB.Sprint3.Task4.V7.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidDataServiceTest()
        {
            DataService ds = new DataService();

            double wait0 = 1231.499;
            Assert.AreEqual(wait0, ds.Calculate(-5, 5), 0.000001);
            double wait1 = -10.022;
            Assert.AreEqual(wait1, ds.Calculate(-3, 5), 0.000001);
        }
    }
}
