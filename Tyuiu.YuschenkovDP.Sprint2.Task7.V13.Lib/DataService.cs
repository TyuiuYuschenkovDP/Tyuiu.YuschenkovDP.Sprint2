using System;
using tyuiu.cources.programming.interfaces.Sprint2;

namespace Tyuiu.YuschenkovDP.Sprint2.Task7.V13.Lib
{
    public class DataService : ISprint2Task7V13
    {
        public bool CheckDotInShadedArea(double x, double y)
        {
            bool res = false;

            if (x >= 0 && y >= 0 && (Math.Pow(x, 2) + Math.Pow(y, 2) <= 1) && (y >= x - 1))
            {
                res = true;
            }
            else
            {
                res = false;
            }

            return res;
        }
    }
}
