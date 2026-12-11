using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using Tyuiu.IzingerVA.Sprint5.Task7.V19.Lib;

namespace Tyuiu.IzingerVA.Sprint5.Task7.V19.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckedExistsFile()
        {
            DataService ds = new DataService();

            string path = Path.Combine(Path.GetTempPath(), "InPutDataFileTask7V19.txt");
            File.WriteAllText(path, "Класс и трасса в России.");

            string savePath = ds.LoadDataAndSave(path);
            FileInfo fileInfo = new FileInfo(savePath);
            bool fileExists = fileInfo.Exists;
            bool wait = true;

            Assert.AreEqual(wait, fileExists);
            Assert.AreEqual("Кла и траа в Роии.", File.ReadAllText(savePath));
        }
    }
}
