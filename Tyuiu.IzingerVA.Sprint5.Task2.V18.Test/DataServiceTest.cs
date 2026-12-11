using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using Tyuiu.IzingerVA.Sprint5.Task2.V18.Lib;

namespace Tyuiu.IzingerVA.Sprint5.Task2.V18.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckedExistsFile()
        {
            DataService ds = new DataService();

            int[,] matrix = new int[3, 3] {
                {  3,  8,  4 },
                { -5, -4, -3 },
                { -9,  0,  2 }
            };

            string path = ds.SaveToFileTextData(matrix);

            FileInfo fileInfo = new FileInfo(path);
            bool fileExists = fileInfo.Exists;
            bool wait = true;

            Assert.AreEqual(wait, fileExists);

            string[] lines = File.ReadAllLines(path);
            CollectionAssert.AreEqual(new string[] { "1;1;1", "0;0;0", "0;0;1" }, lines);
        }
    }
}
