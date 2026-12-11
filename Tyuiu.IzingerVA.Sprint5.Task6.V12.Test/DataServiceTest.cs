using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using Tyuiu.IzingerVA.Sprint5.Task6.V12.Lib;

namespace Tyuiu.IzingerVA.Sprint5.Task6.V12.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckedLoadFromDataFile()
        {
            DataService ds = new DataService();

            string path = Path.Combine(Path.GetTempPath(), "InPutDataFileTask6V12.txt");
            File.WriteAllText(path, "Весенний длинный день в осеннем парке.");

            int res = ds.LoadFromDataFile(path);
            int wait = 3;

            Assert.AreEqual(wait, res);
        }
    }
}
