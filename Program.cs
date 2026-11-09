using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int height;
            int gap;
            int. TryParse(Console.ReadLine(), out height);
            int. TryParse(Console.ReadLine(), out gap);
            for (int i = 0; i < height; i++)
            {


                for (int j = 0; j <= i; j++)
                {
                    Console.Write("#");
                }
                for (int j = 0; j < height - i - 1; j++) ;
                {
                    Console.Write(" ");


                }
                for (int j = 0; j < height - i - 1; j++)
                {
                    Console.Write(" ");
                }

                // 3. Рисуем фиксированный отступ между треугольниками
                for (int j = 0; j < gap; j++)
                {
                    Console.Write(" ");
                }

                // 4. Рисуем второй треугольник (например, перевёрнутый или зеркальный)
                for (int j = 0; j < height - i; j++)
                {
                    Console.Write("#");
                }
                Console.WriteLine();







            }









        }
    }
}
