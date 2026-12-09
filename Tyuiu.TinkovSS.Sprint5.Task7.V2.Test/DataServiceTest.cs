using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.TinkovSS.Sprint5.Task7.V2.Lib;

namespace Tyuiu.TinkovSS.Sprint5.Task7.V2.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidLoadDataAndSave()
        {
            string path = Path.GetTempFileName();
            File.WriteAllText(path, "abc123 def45");

            DataService ds = new DataService();
            string pathSave = ds.LoadDataAndSave(path);

            string res = File.ReadAllText(pathSave);
            string wait = "abc### def##";
            Assert.AreEqual(wait, res);

            File.Delete(path);
        }
    }
}