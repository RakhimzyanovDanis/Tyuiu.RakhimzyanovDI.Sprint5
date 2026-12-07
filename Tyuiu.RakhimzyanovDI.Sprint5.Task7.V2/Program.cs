using System.Reflection.Metadata;
using Tyuiu.RakhimzyanovDI.Sprint5.Task7.V2.Lib;

namespace Tyuiu.RakhimzyanovDI.Sprint5.Task7.V2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5                                                               *");
            Console.WriteLine("* Тема: Добавление к решению итоговых проектов по спринту                     *");
            Console.WriteLine("* Задание #7                                                              *");
            Console.WriteLine("* Вариант #2                                                              *");
            Console.WriteLine("* Выполнил: Рахимзянов Данис Илдусович | ИИПб-26-1                        *");
            Console.WriteLine("***************************************************************************");

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            string path = @"C:\Users\User\source\repos\Tyuiu.RakhimzyanovDI.Sprint5\Tyuiu.RakhimzyanovDI.Sprint5.Task7.V2\bin\Debug\net8.0\InPutDataFileTask7V2.txt";
            string pathSaveFile = @"C:\Users\User\source\repos\Tyuiu.RakhimzyanovDI.Sprint5\Tyuiu.RakhimzyanovDI.Sprint5.Task7.V2\bin\Debug\net8.0\OutPutDataFileTask7V2.txt";

            Console.WriteLine(" Данные находятся в файле: " + path);
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Результат                                                               *");
            Console.WriteLine("***************************************************************************");

            pathSaveFile = ds.LoadDataAndSave(path);

            Console.WriteLine(pathSaveFile);
            Console.ReadKey();
        }
    }
}
