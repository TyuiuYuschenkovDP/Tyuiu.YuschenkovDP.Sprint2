using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.YuschenkovDP.Sprint2.Task4.V5.Lib;

namespace Tyuiu.YuschenkovDP.Sprint2.Task4.V5.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculateConditionTrue()
        {
            DataService ds = new DataService();

            double x = 10;
            double y = 2;

            double res = ds.Calculate(x, y);
            double wait = Math.Round(2 * Math.Pow((10 + 2) / (2 + 1), 10), 3);

            Assert.AreEqual(wait, res);
        }

        [TestMethod]
        public void ValidCalculateConditionFalse()
        {
            DataService ds = new DataService();

            double x = 2;
            double y = 5;

            double res = ds.Calculate(x, y);
            double wait = Math.Round(Math.Pow(2, 2) + 10 * 2 + (1.0 / 5), 3);

            Assert.AreEqual(wait, res);
        }
    }
}
