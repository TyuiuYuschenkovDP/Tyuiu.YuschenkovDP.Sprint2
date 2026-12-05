using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.YuschenkovDP.Sprint2.Task3.V27.Lib;

namespace Tyuiu.YuschenkovDP.Sprint2.Task3.V27.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculateZero()
        {
            DataService ds = new DataService();
            double x = 0;
            double res = ds.Calculate(x);
            double wait = 0.25;
            Assert.AreEqual(wait, res);
        }

        [TestMethod]
        public void ValidCalculateInInterval()
        {
            DataService ds = new DataService();
            double x = -1;
            double res = ds.Calculate(x);
            double wait = 4;
            Assert.AreEqual(wait, res);
        }
    }
}
