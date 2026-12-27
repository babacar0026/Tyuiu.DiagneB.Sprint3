using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.DiagneB.Sprint3.Task6.V11.Lib;

namespace Tyuiu.DiagneB.Sprint3.Task6.V11.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidGetSumTheDivisors()
        {
            DataService ds = new DataService();
            int startValue = 10;
            int stopValue = 19;
            int res = ds.GetSumTheDivisors(startValue, stopValue);
            Assert.AreEqual(135, res);
        }
    }
}
