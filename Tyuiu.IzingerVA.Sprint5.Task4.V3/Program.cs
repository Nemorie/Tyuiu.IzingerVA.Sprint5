using System;
using System.IO;
using Tyuiu.IzingerVA.Sprint5.Task4.V3.Lib;

namespace Tyuiu.IzingerVA.Sprint5.Task4.V3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #5 | Выполнил: Изингер В. А. | РППб-26-1";

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5                                                               *");
            Console.WriteLine("* Тема: Чтение данных из текстового файла                                 *");
            Console.WriteLine("* Задание #4                                                              *");
            Console.WriteLine("* Вариант #3                                                              *");
            Console.WriteLine("* Выполнил: Изингер Владислав Александрович | РППб-26-1                   *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Дан файл InPutDataFileTask4V3.txt, в котором есть вещественное          *");
            Console.WriteLine("* значение. Прочитать значение из файла и подставить вместо X в формуле   *");
            Console.WriteLine("* y = (sin(x) + 4) / x - 1.25 * x. Вычислить значение по формуле          *");
            Console.WriteLine("* (полученное значение округлить до трёх знаков после запятой) и вернуть  *");
            Console.WriteLine("* полученный результат на консоль.                                        *");
            Console.WriteLine("*                                                                         *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            string path = Path.Combine(Path.GetTempPath(), "InPutDataFileTask4V3.txt");
            if (!File.Exists(path))
            {
                File.WriteAllText(path, "2.5");
            }
            Console.WriteLine("Данные находятся в файле: " + path);

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            double res = ds.LoadFromDataFile(path);
            Console.WriteLine(res);

            Console.ReadLine();
        }
    }
}
