nusing tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.TinkovSS.Sprint5.Task7.V2.Lib
{
    public class DataService : ISprint5Task7V2
    {
        public string LoadDataAndSave(string path)
        {
            string pathSave = Path.Combine(Path.GetTempPath(), "OutPutDataFileTask7V2.txt");

            string text = File.ReadAllText(path);
            string res = "";

            foreach (char c in text)
            {
                if (char.IsDigit(c))
                {
                    res += '#';
                }
                else
                {
                    res += c;
                }
            }

            File.WriteAllText(pathSave, res);
            return pathSave;
        }
    }
}