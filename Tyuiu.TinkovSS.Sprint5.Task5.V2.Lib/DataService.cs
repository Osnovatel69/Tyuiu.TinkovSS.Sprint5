using System;
using System.Globalization;
using System.IO;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.TinkovSS.Sprint5.Task5.V2.Lib
{
    public class DataService : ISprint5Task5V2
    {
        public double LoadFromDataFile(string path)
        {
            double sum = 0;
            int count = 0;

            using (StreamReader reader = new StreamReader(path))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    // Разделяем строку по пробелам и знакам табуляции
                    string[] values = line.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);

                    foreach (string val in values)
                    {
                        // Заменяем точку на запятую для универсального парсинга
                        string formattedVal = val.Replace('.', ',');

                        if (double.TryParse(formattedVal, NumberStyles.Any, new CultureInfo("ru-RU"), out double number))
                        {
                            if (number > 0)
                            {
                                sum += number;
                                count++;
                            }
                        }
                    }
                }
            }

            if (count == 0)
            {
                return 0;
            }

            return Math.Round(sum / count, 3);
        }
    }
}