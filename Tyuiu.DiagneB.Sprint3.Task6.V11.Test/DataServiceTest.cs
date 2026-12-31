using System;
using System.IO;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.DiagneB.Sprint3.Task6.V11.Lib;

namespace Tyuiu.DiagneB.Sprint3.Task6.V11.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidDataServiceTest()
        {
            DataService ds = new DataService();

            Assert.AreEqual(9, ds.GetSumTheDivisors(10, 19));
        }
    }
}
