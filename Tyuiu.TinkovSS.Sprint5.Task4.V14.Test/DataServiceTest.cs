using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.TinkovSS.Sprint5.Task4.V14.Lib;

namespace Tyuiu.TinkovSS.Sprint5.Task4.V14.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckedExistsFile()
        {
            string path = Path.Combine(Path.GetTempPath(), "InPutDataFileTask4V0.txt");
            File.WriteAllText(path, "2");

            FileInfo fileInfo = new FileInfo(path);
            bool fileExists = fileInfo.Exists;

            Assert.AreEqual(true, fileExists);
        }

        [TestMethod]
        public void ValidCalc()
        {
            DataService ds = new DataService();

            string path = Path.Combine(Path.GetTempPath(), "InPutDataFileTask4V0_test.txt");
            // x = 2: sin(8) + 2/2 = 0.989358... + 1 = 1.989
            File.WriteAllText(path, "2");

            double res = ds.LoadFromDataFile(path);
            double wait = 1.989;

            Assert.AreEqual(wait, res);
        }
    }
}