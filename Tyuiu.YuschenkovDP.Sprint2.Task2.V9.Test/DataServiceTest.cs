using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.YuschenkovDP.Sprint2.Task2.V9.Lib;

namespace Tyuiu.YuschenkovDP.Sprint2.Task2.V9.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCheckDotInShadedAreaTrue()
        {
            DataService ds = new DataService();

            int x = 8;
            int y = 6;

            bool res = ds.CheckDotInShadedArea(x, y);
            bool wait = true;

            Assert.AreEqual(wait, res);
        }

        [TestMethod]
        public void ValidCheckDotInShadedAreaFalse()
        {
            DataService ds = new DataService();

            int x = 1;
            int y = 1;

            bool res = ds.CheckDotInShadedArea(x, y);
            bool wait = false;

            Assert.AreEqual(wait, res);
        }
    }
}
