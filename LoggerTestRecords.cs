using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_Assignment1_Abel
{
    [TestClass]
    public class LoggerTestsRecords
    {
        private readonly string _folder =
            Path.Combine(Path.GetTempPath(), "DuelTests_" + Guid.NewGuid().ToString("N"));
        private readonly string _originalPath = Logger.Instance.FilePath;

        [TestCleanup]
        public void Cleanup()
        {
            Logger.Instance.SetFilePath(_originalPath); // restore the singleton
            if (Directory.Exists(_folder))
                Directory.Delete(_folder, true);
        }

        [TestMethod]
        public void Instance_ReturnsTheSameObjectEveryTime()
        {
            Assert.AreSame(Logger.Instance, Logger.Instance);
        }

        [TestMethod]
        public void Log_AppendsTimestampedLines()
        {
            string path = Path.Combine(_folder, "log.txt");
            Logger.Instance.SetFilePath(path);
            Logger.Instance.ClearError();

            Logger.Instance.Log("First event");
            Logger.Instance.Log("Second event");

            string[] lines = File.ReadAllLines(path);
            Assert.AreEqual(2, lines.Length);
            StringAssert.EndsWith(lines[0], "First event");
            StringAssert.StartsWith(lines[0], "[");
            Assert.IsNull(Logger.Instance.LastError);
        }
    }
}
