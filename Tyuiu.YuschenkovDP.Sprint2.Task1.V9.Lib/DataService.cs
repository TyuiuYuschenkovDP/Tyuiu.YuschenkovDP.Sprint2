using tyuiu.cources.programming.interfaces.Sprint2;

namespace Tyuiu.YuschenkovDP.Sprint2.Task1.V9.Lib
{
    public class DataService : ISprint2Task1V9
    {
        public bool[] GetLogicOperations(int a, int b, int c, int d)
        {
            bool[] res = new bool[6];

            res[0] = (a + c == b) && (d - b > c);   // 189 == 335 (False) && 143 > 174 (False) -> False
            res[1] = (a != b) & (c >= d);          // 15 != 335 (True) & 174 >= 478 (False) -> False
            res[2] = (a < b) || (c == d);          // 15 < 335 (True) || 174 == 478 (False) -> True
            res[3] = (a > b) | (c > d);            // 15 > 335 (False) | 174 > 478 (False) -> False
            res[4] = (a <= b) ^ (c > d);           // 15 <= 335 (True) ^ 174 > 478 (False) -> True
            res[5] = !(a < b);                     // !(15 < 335) -> !True -> False

            return res;
        }

        
    }
}


