using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.YuschenkovDP.Sprint2.Task5.V9.Lib;

namespace Tyuiu.YuschenkovDP.Sprint2.Task5.V9.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidFindDateOfNextDayInMonth()
        {
            DataService ds = new DataService();

            int m = 3;
            int n = 15;

            string res = ds.FindDateOfNextDay(m, n);
            string wait = "16.03";

            Assert.AreEqual(wait, res);
        }

        [TestMethod]
        public void ValidFindDateOfNextDayEndOfMonth()
        {
            DataService ds = new DataService();

            int m = 2;
            int n = 28;

            string res = ds.FindDateOfNextDay(m, n);
            string wait = "01.03";

            Assert.AreEqual(wait, res);
        }
    }
}
