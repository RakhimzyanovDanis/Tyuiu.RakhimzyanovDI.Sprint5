using Tyuiu.RakhimzyanovDI.Sprint5.Task6.V18.Lib;

namespace Tyuiu.RakhimzyanovDI.Sprint5.Task6.V18.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalc()
        {
            DataService ds = new DataService();
            string path = @"C:\Users\User\source\repos\Tyuiu.RakhimzyanovDI.Sprint5\Tyuiu.RakhimzyanovDI.Sprint5.Task6.V18\bin\Debug\net8.0\InPutDataFileTask6V18.txt";

            var res = ds.LoadFromDataFile(path);
            int wait = 2;
            Assert.AreEqual(wait, res);
        }

        [TestMethod]
        public void CheckedExistsFile()
        {
            string path = @"C:\Users\User\source\repos\Tyuiu.RakhimzyanovDI.Sprint5\Tyuiu.RakhimzyanovDI.Sprint5.Task6.V18\bin\Debug\net8.0\InPutDataFileTask6V18.txt";

            FileInfo fileInfo = new FileInfo(path);
            bool fileExists = fileInfo.Exists;
            bool wait = true;
            Assert.AreEqual(wait, fileExists);
        } 
    }
}
