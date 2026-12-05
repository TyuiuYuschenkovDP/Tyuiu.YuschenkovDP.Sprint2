using tyuiu.cources.programming.interfaces.Sprint2;

namespace Tyuiu.YuschenkovDP.Sprint2.Task0.V18.Lib
{

    public class DataService : ISprint2Task0V18
    {
        public bool[] GetCompareOperations(int x, int y)
        {
            bool[] res = new bool[6];

                res[0] = x == y;          // 5105 == 475 -> False
                res[1] = x != y;          // 5105 != 475 -> True
                res[2] = x - 5000 < y;    // 105 < 475   -> True
                res[3] = x > y;           // 5105 > 475  -> True
                res[4] = x - 4630 <= y;   // 475 <= 475  -> True
                res[5] = x - 5000 >= y;   // 105 >= 475  -> False

                return res;
            }

        
    }
    }


