using tyuiu.cources.programming.interfaces.Sprint5;
using System.IO;
using System.Net.Mail;

namespace Tyuiu.RakhimzyanovDI.Sprint5.Task7.V2.Lib
{
    public class DataService : ISprint5Task7V2
    {
        public string LoadDataAndSave(string path)
        {
            string tempDir = Path.GetTempPath();
            string pathSaveFile = Path.Combine(tempDir, "OutputFileTask7.txt");
            FileInfo fileInfo = new FileInfo(pathSaveFile);
            bool fileExists = fileInfo.Exists;

            if (fileExists)
            {
                File.Delete(pathSaveFile);
            }

            string strLine = "";
            using (StreamReader reader = new StreamReader(path))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    for (int i = 0; i < line.Length; i++)
                    {
                        if (char.IsDigit(line[i]))
                        {
                            strLine = strLine + '#';
                        }
                        else
                        {
                            strLine = strLine + line[i]; 
                        }
                    }
                    File.AppendAllText(pathSaveFile, strLine + Environment.NewLine);
                    strLine = "";
                }
            }
            return pathSaveFile;
        }
    }
}
