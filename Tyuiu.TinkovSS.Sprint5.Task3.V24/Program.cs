using System;
using System.IO;
using Tyuiu.TinkovSS.Sprint5.Task3.V24.Lib;

namespace Tyuiu.TinkovSS.Sprint5.Task3.V24
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #5 | Выполнил: Тиньков С. С. | СмартБ-2X";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5                                                               *");
            Console.WriteLine("* Тема: Потоковый ввод/вывод данных. Запись данных в бинарный файл        *");
            Console.WriteLine("* Задание #3                                                              *");
            Console.WriteLine("* Вариант #24                                                             *");
            Console.WriteLine("* Выполнил: Тиньков С. С.                                                 *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Дано выражение F(x) = 6.1x^3 + 0.23x^2 + 1.04x, вычислить его           *");
            Console.WriteLine("* значение при x = 3, результат сохранить в бинарный файл                 *");
            Console.WriteLine("* OutPutFileTask3.bin и вывести на консоль. Округлить до 3 знаков.        *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            int x = 3;
            Console.WriteLine("x = " + x);

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            string res = ds.SaveToFileTextData(x);

            Console.WriteLine("Файл создан: " + res);
            Console.WriteLine("Создан со следующим содержимым:");

            using (BinaryReader reader = new BinaryReader(File.Open(res, FileMode.Open)))
            {
                double resultValue = reader.ReadDouble();
                Console.WriteLine(resultValue);
            }

            Console.ReadKey();
        }
    }
}