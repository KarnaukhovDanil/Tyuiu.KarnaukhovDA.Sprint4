using System.Reflection.Metadata;
using Tyuiu.KarnaukhovDA.Sprint4.Task7.V7.Lib;
internal class Program
{
    private static void Main(string[] args)
    {
        DataService ds = new DataService();

        Console.Title = "Спринт #4 | Выполнил: Карнаухов Д. А. | СМАРТб-25-1";
        Console.WriteLine("*********************************************************************************************************");
        Console.WriteLine("* Спринт #4                                                                                             *");
        Console.WriteLine("* Тема: Добавление к решению итоговых проектов по спринту                                               *");
        Console.WriteLine("* Задание #7                                                                                            *");
        Console.WriteLine("* Вариант #7                                                                                            *");
        Console.WriteLine("* Выполнил: Карнаухов Даниил Александрович | СМАРТб-25-1                                                *");
        Console.WriteLine("*********************************************************************************************************");
        Console.WriteLine("* УСЛОВИЕ:                                                                                              *");
        Console.WriteLine("* Дана строка из одноразрядных цифр \"31415926\". Преобразуйте ее в матрицу 4 на 2                      *");
        Console.WriteLine("* и подсчитайте количество нечетных чисел в матрице.                                                    *");


        Console.WriteLine("*********************************************************************************************************");
        Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                                                      *");
        Console.WriteLine("*********************************************************************************************************");

        int n = 4;
        int m = 2;
        string str = "31415926";

        
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < m; j++)
            {
                int num = int.Parse(str.Substring(i * m + j, 1));
                Console.Write($"{num}\t");
            }
            Console.WriteLine();
            Console.WriteLine(); 
        }

        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
        Console.WriteLine("***************************************************************************");

        int res = ds.Calculate(n, m, str);
        Console.WriteLine($"\nКоличество нечетных чисел = {res}");

        Console.ReadKey();
    }
}