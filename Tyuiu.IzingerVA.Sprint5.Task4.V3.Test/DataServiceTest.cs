using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using Tyuiu.IzingerVA.Sprint5.Task4.V3.Lib;

namespace Tyuiu.IzingerVA.Sprint5.Task4.V3.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckedLoadFromDataFile()
        {
            DataService ds = new DataService();

            string path = Path.Combine(Path.GetTempPath(), "InPutDataFileTask4V3.txt");
            File.WriteAllText(path, "2.5");

            double res = ds.LoadFromDataFile(path);
            double wait = -1.286;

            Assert.AreEqual(wait, res);
        }
    }
}
