using System;
using System.Globalization;
using System.IO;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.IzingerVA.Sprint5.Task5.V18.Lib
{
    public class DataService : ISprint5Task5V18
    {
        public double LoadFromDataFile(string path)
        {
            double res = 1;
            bool found = false;

            using (StreamReader reader = new StreamReader(path))
            {
                string? line;
                while ((line = reader.ReadLine()) != null)
                {
                    string[] parts = line.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                    for (int i = 0; i < parts.Length; i++)
                    {
                        string token = parts[i].Replace(',', '.');
                        if (double.TryParse(token, NumberStyles.Any, CultureInfo.InvariantCulture, out double number))
                        {
                            if (number % 1 == 0 && Math.Abs(number) >= 10 && Math.Abs(number) <= 99)
                            {
                                res *= number;
                                found = true;
                            }
                        }
                    }
                }
            }

            if (!found)
            {
                return 0;
            }

            return Math.Round(res, 3);
        }
    }
}
