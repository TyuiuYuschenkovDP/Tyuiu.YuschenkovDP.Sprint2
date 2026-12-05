using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.YuschenkovDP.Sprint2.Task6.V11.Lib;

namespace Tyuiu.YuschenkovDP.Sprint2.Task6.V11.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidFindDateOfNextDayInMonth()
        {
            DataService ds = new DataService();

            int g = 2025;
            int m = 5;
            int n = 10;

            string res = ds.FindDateOfNextDay(g, m, n);
            string wait = "11.05.2025";

            Assert.AreEqual(wait, res);
        }

        [TestMethod]
        public void ValidFindDateOfNextDayEndOfYear()
        {
            DataService ds = new DataService();

            int g = 2025;
            int m = 12;
            int n = 31;

            string res = ds.FindDateOfNextDay(g, m, n);
            string wait = "01.01.2026";

            Assert.AreEqual(wait, res);
        }
    }
}
