using System;
using System.IO;
using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.TinkovSS.Sprint5.Task4.V14.Lib
{
    public class DataService : ISprint5Task4V14
    {
        public double LoadFromDataFile(string path)
        {
            string strX = File.ReadAllText(path).Trim();
            strX = strX.Replace('.', ',');

            double x = Convert.ToDouble(strX);

            // y = sin(x^3) + 2 / x
            double y = Math.Sin(Math.Pow(x, 3)) + (2.0 / x);

            return Math.Round(y, 3);
        }
    }
}