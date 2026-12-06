using Tyuiu.RakhimzyanovDI.Sprint5.Task3.V20.Lib;

namespace Tyuiu.RakhimzyanovDI.Sprint5.Task3.V20.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void CheckedExistsFile()
        {
            string path = @"C:\Users\User\AppData\Local\Temp\OutputFileTask3.bin";

            FileInfo fileInfo = new FileInfo(path);
            bool fileExists = fileInfo.Exists;
            bool wait = true;
            Assert.AreEqual(wait, fileExists);
        }
    }
}
