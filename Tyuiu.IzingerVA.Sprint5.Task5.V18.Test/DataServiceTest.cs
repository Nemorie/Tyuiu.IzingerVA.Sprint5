using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using Tyuiu.IzingerVA.Sprint5.Task5.V18.Lib;

namespace Tyuiu.IzingerVA.Sprint5.Task5.V18.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckedLoadFromDataFile()
        {
            DataService ds = new DataService();

            string path = Path.Combine(Path.GetTempPath(), "InPutDataFileTask5V18.txt");
            File.WriteAllText(path, "4 11.2 2.5 15 102 -8 2");

            double res = ds.LoadFromDataFile(path);
            double wait = 168;

            Assert.AreEqual(wait, res);
        }
    }
}
