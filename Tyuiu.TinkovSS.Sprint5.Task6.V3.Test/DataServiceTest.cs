using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.TinkovSS.Sprint5.Task6.V3.Lib;

namespace Tyuiu.TinkovSS.Sprint5.Task6.V3.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidLoadFromDataFile()
        {
            string path = Path.GetTempFileName();
            File.WriteAllText(path, "Hello мир 123 World!");

            DataService ds = new DataService();
            int res = ds.LoadFromDataFile(path);

            int wait = 10;
            Assert.AreEqual(wait, res);

            File.Delete(path);
        }
    }
}