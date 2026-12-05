using tyuiu.cources.programming.interfaces.Sprint2;

namespace Tyuiu.YuschenkovDP.Sprint2.Task6.V11.Lib
{
    public class DataService : ISprint2Task6V11
    {
       

        public string FindDateOfNextDay(int g, int m, int n)
        {
            int daysInMonth = m switch
            {
                1 or 3 or 5 or 7 or 8 or 10 or 12 => 31,
                4 or 6 or 9 or 11 => 30,
                2 => 28,
                _ => 30
            };

            int nextDay = n + 1;
            int nextMonth = m;
            int nextYear = g;

            if (nextDay > daysInMonth)
            {
                nextDay = 1;
                nextMonth++;

                if (nextMonth > 12)
                {
                    nextMonth = 1;
                    nextYear++;
                }
            }

            string dayStr = nextDay < 10 ? $"0{nextDay}" : nextDay.ToString();
            string monthStr = nextMonth < 10 ? $"0{nextMonth}" : nextMonth.ToString();

            return $"{dayStr}.{monthStr}.{nextYear}";
        }
    }
}
