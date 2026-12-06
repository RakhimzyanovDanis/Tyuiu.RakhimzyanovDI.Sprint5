using Tyuiu.RakhimzyanovDI.Sprint5.Task2.V18.Lib;

namespace Tyuiu.RakhimzyanovDI.Sprint5.Task2.V18.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void CheckedExistsFile()
        {
            string path = @"C:\Users\User\AppData\Local\Temp\OutputFileTask2.csv";

            FileInfo fileInfo = new FileInfo(path);
            bool fileExists = fileInfo.Exists;
            bool wait = true;
            Assert.AreEqual(wait, fileExists);
        }
    }
}
