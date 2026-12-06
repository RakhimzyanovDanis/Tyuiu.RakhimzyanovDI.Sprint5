using System.Text;

using tyuiu.cources.programming.interfaces.Sprint5;
using System.IO;

namespace Tyuiu.RakhimzyanovDI.Sprint5.Task3.V20.Lib
{
    public class DataService : ISprint5Task3V20
    {
        public string SaveToFileTextData(int x)
        {
            string tempDir = Path.GetTempPath();
            string path = Path.Combine(tempDir, "OutputFileTask3.bin");
            
            double y = (double)x / Math.Sqrt((Math.Pow((double)x, 2)) + (double)x);
            y = Math.Round(y, 3);

            using (BinaryWriter writer = new BinaryWriter(File.Open(path, FileMode.OpenOrCreate), Encoding.UTF8))
            {
                writer.Write(BitConverter.GetBytes(y));
            }       

            return path;
        }
    }
}
