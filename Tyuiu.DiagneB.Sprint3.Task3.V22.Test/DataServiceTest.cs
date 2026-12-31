using System;
using System.IO;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.DiagneB.Sprint3.Task3.V22.Lib;

namespace Tyuiu.DiagneB.Sprint3.Task3.V22.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidDataServiceTest()
        {
            DataService ds = new DataService();

            Assert.AreEqual(3, ds.GetMaxCharCount("tbtbbb dsfbg bbg", 'b'));
            Assert.AreEqual(4, ds.GetMaxCharCount("aaabaaaa", 'a'));
            Assert.AreEqual(0, ds.GetMaxCharCount("abc", 'z'));
        }
    }
}
