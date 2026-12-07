using tyuiu.cources.programming.interfaces.Sprint5;
using System.IO;

namespace Tyuiu.RakhimzyanovDI.Sprint5.Task5.V4.Lib
{
    public class DataService : ISprint5Task5V4
    {
        public double LoadFromDataFile(string path)
        {
            double res = 1.0;
            string text = File.ReadAllText(path);

            string[] parts = text.Split(new[] { ' ', '\r', '\n', '\t' },
                StringSplitOptions.RemoveEmptyEntries);

            foreach (string str in parts)
            {
                if (double.TryParse(str.Trim(),
                        System.Globalization.CultureInfo.InvariantCulture,
                        out double number) && number % 1 != 0)
                {
                    res *= number;
                }
            }
            return Math.Round(res, 3);
        }

    }
}

