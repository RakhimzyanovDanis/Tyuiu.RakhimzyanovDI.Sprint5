using tyuiu.cources.programming.interfaces.Sprint5;
using System.IO;


namespace Tyuiu.RakhimzyanovDI.Sprint5.Task4.V28.Lib
{
    public class DataService : ISprint5Task4V28
    {
        public double LoadFromDataFile(string path)
        {
            string strX = File.ReadAllText(path).Trim();
            double x = Convert.ToDouble(strX.Replace(',', '.'),
                        System.Globalization.CultureInfo.InvariantCulture);
            double res = Math.Round((3 * Math.Pow(x, 3)) / (Math.Sin(x)), 3);
            return res;
        }
    }
}
