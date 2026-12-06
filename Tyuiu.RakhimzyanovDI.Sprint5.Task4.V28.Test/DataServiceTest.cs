using Tyuiu.RakhimzyanovDI.Sprint5.Task4.V28.Lib;

namespace Tyuiu.RakhimzyanovDI.Sprint5.Task4.V28.Test
{
    [TestClass]
    public sealed class DataServiceTest 
    {
        [TestMethod]
        public void CheckedExistsFile()
        {
            string path = @"C:\Users\User\source\repos\Tyuiu.RakhimzyanovDI.Sprint5\Tyuiu.RakhimzyanovDI.Sprint5.Task4.V28\bin\Debug\net8.0\InPutDataFileTask4V28.txt";

            FileInfo fileInfo = new FileInfo(path);
            bool fileExists = fileInfo.Exists;
            bool wait = true;
            Assert.AreEqual(wait, fileExists);
        }
    }
}
