using System;
using tyuiu.cources.programming.interfaces.Sprint2;
namespace Tyuiu.YuschenkovDP.Sprint2.Task4.V5.Lib
{
    public class DataService : ISprint2Task4V5
    {
        

        public double Calculate(double x, double y)
        {
            double z = x > y + 5
                ? y * Math.Pow((x + 2) / (y + 1), x)
                : Math.Pow(x, 2) + 10 * x + (1 / y);

            return Math.Round(z, 3);
        }
    }
}
