using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.TinkovSS.Sprint5.Task5.V2.Lib;

namespace Tyuiu.TinkovSS.Sprint5.Task5.V2.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckedExistsFile()
        {
            string path = Path.Combine(Path.GetTempPath(), "InPutDataFileTask5V2.txt");
            File.WriteAllText(path, "1");

            FileInfo fileInfo = new FileInfo(path);
            bool fileExists = fileInfo.Exists;

            Assert.AreEqual(true, fileExists);
        }

        [TestMethod]
        public void ValidCalc()
        {
            DataService ds = new DataService();

            // Создаем временный тестовый файл
            string path = Path.GetTempFileName();

            // Тестовые данные: положительные 2, 4.5, 8.5 -> сумма 15, кол-во 3, ср. знач = 5
            // Отрицательные (-3, -10.2) и ноль (0) не должны учитываться
            string content = "-3 2 0 -10.2 4.5 8.5";
            File.WriteAllText(path, content);

            double res = ds.LoadFromDataFile(path);
            double wait = 5.0;

            Assert.AreEqual(wait, res);

            // Удаляем временный файл после проверки
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
    }
}