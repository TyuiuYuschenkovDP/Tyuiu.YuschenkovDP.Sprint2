using tyuiu.cources.programming.interfaces.Sprint2;

namespace Tyuiu.YuschenkovDP.Sprint2.Task2.V9.Lib
{
    public class DataService : ISprint2Task2V9
    {
        
        public bool CheckDotInShadedArea(int x, int y)
        {
            bool res = false;

            // Левая часть (вертикальная полоса x = 3 с y = 4..10 и выступ вправо по y = 10 до x = 5)
            bool leftBar = (x == 3 && y >= 4 && y <= 10) || (y == 10 && x >= 3 && x <= 5);

            // Правая часть (область в строках y = 3..12 и столбцах x = 6..10)
            bool rightArea =
                (y == 3 && x >= 8 && x <= 9) ||
                (y == 4 && x >= 7 && x <= 10) ||
                (y >= 5 && y <= 9 && x >= 6 && x <= 10) ||
                (y == 10 && x >= 7 && x <= 10) ||
                (y == 11 && x >= 7 && x <= 9) ||
                (y == 12 && x >= 7 && x <= 8);

            if (leftBar || rightArea)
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
