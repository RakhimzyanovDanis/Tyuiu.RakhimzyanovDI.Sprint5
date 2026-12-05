using tyuiu.cources.programming.interfaces.Sprint5;

using System.IO;

namespace Tyuiu.RakhimzyanovDI.Sprint5.Task0.V6.Lib


{
    public class DataService : ISprint5Task0V6
    {
        public string SaveToFileTextData(int x)
        {
            string tempDir = Path.GetTempPath();
            string path = Path.Combine(tempDir, "OutputFileTask0.txt");
            double y = (double)x / Math.Sqrt((Math.Pow((double)x, 2)) + (double)x);
            y = Math.Round(y, 3);
            File.WriteAllText(path, Convert.ToString(y));
            return path;
        }
    }
}