using System;
using System.IO;
using Tyuiu.IzingerVA.Sprint5.Task7.V19.Lib;

namespace Tyuiu.IzingerVA.Sprint5.Task7.V19
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #5 | Выполнил: Изингер В. А. | РППб-26-1";

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5                                                               *");
            Console.WriteLine("* Тема: Добавление к решению итоговых проектов по спринту                 *");
            Console.WriteLine("* Задание #7                                                              *");
            Console.WriteLine("* Вариант #19                                                             *");
            Console.WriteLine("* Выполнил: Изингер Владислав Александрович | РППб-26-1                   *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Дан файл InPutDataFileTask7V19.txt, в котором есть набор символьных     *");
            Console.WriteLine("* данных. Удалить все удвоенные буквы \"сс\" из файла. Полученный результат *");
            Console.WriteLine("* сохранить в файл OutPutDataFileTask7V19.txt.                           *");
            Console.WriteLine("*                                                                         *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            string path = Path.Combine(Path.GetTempPath(), "InPutDataFileTask7V19.txt");
            if (!File.Exists(path))
            {
                File.WriteAllText(path, "Ссловарные сслова сс удвоенной ссогласной нн");
            }
            Console.WriteLine("Данные находятся в файле: " + path);

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            string pathSaveFile = ds.LoadDataAndSave(path);
            Console.WriteLine("Находится в файле: " + pathSaveFile);
            Console.WriteLine(File.ReadAllText(pathSaveFile));

            Console.ReadLine();
        }
    }
}
