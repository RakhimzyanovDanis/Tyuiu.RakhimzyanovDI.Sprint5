using Tyuiu.RakhimzyanovDI.Sprint5.Task5.V4.Lib;

namespace Tyuiu.RakhimzyanovDI.Sprint5.Task5.V4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5                                                               *");
            Console.WriteLine("* Тема: Чтение набора данных из текстового файла                          *");
            Console.WriteLine("* Задание #5                                                              *");
            Console.WriteLine("* Вариант #4                                                              *");
            Console.WriteLine("* Выполнил: Рахимзянов Данис Илдусович | ИИПб-26-1                        *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Дан файл С:\\DataSprint5\\InPutDataFileTask5V4.txt (файл взять из       *");
            Console.WriteLine("* архива согласно вашему варианту. \r\n\r\nСоздать папку в ручную         *");
            Console.WriteLine("* С:\\DataSprint5\\ и скопировать в неё файл) в котором есть набор        *");
            Console.WriteLine("* значений. Найти произведение всех вещественных чисел в файле.           *");
            Console.WriteLine("* Полученный результат вывести на консоль. У вещественных значений        *");
            Console.WriteLine("* округлить до трёх знаков после запятой                                  *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            string path = @"C:\Users\User\source\repos\Tyuiu.RakhimzyanovDI.Sprint5\Tyuiu.RakhimzyanovDI.Sprint5.Task5.V4\bin\Debug\net8.0\InPutDataFileTask5V4.txt";

            Console.WriteLine(" Данные находятся в файле: " + path);
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Результат                                                               *");
            Console.WriteLine("***************************************************************************");

            double res = ds.LoadFromDataFile(path);

            Console.WriteLine("Произведеие элементов файла = " + res);
            Console.ReadKey();
        }
    }
    
}
