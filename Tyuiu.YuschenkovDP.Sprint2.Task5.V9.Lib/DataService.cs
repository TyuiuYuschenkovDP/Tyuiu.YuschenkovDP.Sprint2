using tyuiu.cources.programming.interfaces.Sprint2;

namespace Tyuiu.YuschenkovDP.Sprint2.Task5.V9.Lib
{
    public class DataService : ISprint2Task5V9
    {
        

        public string FindDateOfNextDay(int m, int n)
        {
            int daysInMonth;

            switch (m)
            {
                case 1:
                case 3:
                case 5:
                case 7:
                case 8:
                case 10:
                case 12:
                    daysInMonth = 31;
                    break;

                case 4:
                case 6:
                case 9:
                case 11:
                    daysInMonth = 30;
                    break;

                case 2:
                    daysInMonth = 28;
                    break;

                default:
                    daysInMonth = 30;
                    break;
            }

            int nextDay = n + 1;
            int nextMonth = m;

            if (nextDay > daysInMonth)
            {
                nextDay = 1;
                nextMonth = m + 1;
            }

            string dayStr = nextDay < 10 ? $"0{nextDay}" : nextDay.ToString();
            string monthStr = nextMonth < 10 ? $"0{nextMonth}" : nextMonth.ToString();

            return $"{dayStr}.{monthStr}";
        }
    }
}
