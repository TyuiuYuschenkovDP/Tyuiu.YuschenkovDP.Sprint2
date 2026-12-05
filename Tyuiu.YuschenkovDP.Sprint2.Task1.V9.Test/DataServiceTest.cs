using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.YuschenkovDP.Sprint2.Task1.V9.Lib;

namespace Tyuiu.YuschenkovDP.Sprint2.Task1.V9.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidGetCompareOperations()
        {
            DataService ds = new DataService();

            int a = 15;
            int b = 335;
            int c = 174;
            int d = 478;

            bool[] res = ds.GetCompareOperations(a, b, c, d);
            bool[] wait = new bool[6] { false, false, true, false, true, false };

            CollectionAssert.AreEqual(wait, res);
        }
    }
}


