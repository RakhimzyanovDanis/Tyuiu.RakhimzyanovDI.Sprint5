using tyuiu.cources.programming.interfaces.Sprint5;
using System.IO;

namespace Tyuiu.RakhimzyanovDI.Sprint5.Task6.V18.Lib;

public class DataService : ISprint5Task6V18
{
    public int LoadFromDataFile(string path)
    {
        int count = 0;
        try
        {
            string tempFilePath = Path.GetTempFileName();
            File.Copy(path, tempFilePath, true);

            using (StreamReader reader = new StreamReader(tempFilePath))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string trimmedLine = line.Trim();
                    if (trimmedLine.Length == 0) continue;

                    string[] parts = trimmedLine.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                    foreach (string part in parts)
                    {
                        if (part.Length == 1 && char.IsDigit(part[0]))
                        {
                            count++;
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Ошибка при работе с файлом: " + ex.Message);
        }
        return count;
    }
}
