using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using Tyuiu.IzingerVA.Sprint5.Task3.V21.Lib;

namespace Tyuiu.IzingerVA.Sprint5.Task3.V21.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckedExistsFile()
        {
            DataService ds = new DataService();
            string path = ds.SaveToFileTextData(3);

            FileInfo fileInfo = new FileInfo(path);
            bool fileExists = fileInfo.Exists;
            bool wait = true;

            Assert.AreEqual(wait, fileExists);

            using (BinaryReader reader = new BinaryReader(File.Open(path, FileMode.Open)))
            {
                double res = reader.ReadDouble();
                Assert.AreEqual(1.741, res);
            }
        }
    }
}
