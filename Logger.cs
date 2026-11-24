using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_Assignment1_Abel
{
    /// <summary>
    /// Singleton: one shared logger writes timestamped lines to a TXT file. A logging failure must
    /// never crash a duel, so I/O errors are stored in LastError for the UI to report afterwards.
    /// </summary>
    public sealed class Logger
    {
        private static readonly Logger _instance = new Logger();
        private readonly object _lock = new object();
        private string _filePath;

        private Logger()
        {
            _filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "duel_log.txt");
        }

        public static Logger Instance { get { return _instance; } }

        public string FilePath { get { return _filePath; } }
        public string LastError { get; private set; }

        public void SetFilePath(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
                throw new ArgumentException("Log path cannot be empty.", nameof(path));
            _filePath = path;
        }

        public void ClearError()
        {
            LastError = null;
        }

        public void Log(string message)
        {
            lock (_lock)
            {
                try
                {
                    string directory = Path.GetDirectoryName(Path.GetFullPath(_filePath));
                    if (!string.IsNullOrEmpty(directory))
                        Directory.CreateDirectory(directory);

                    File.AppendAllText(_filePath,
                        "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "] " + message + Environment.NewLine);
                }
                catch (IOException ex)
                {
                    LastError = ex.Message;
                }
                catch (UnauthorizedAccessException ex)
                {
                    LastError = ex.Message;
                }
                catch (ArgumentException ex)
                {
                    LastError = ex.Message;
                }
                catch (NotSupportedException ex)
                {
                    LastError = ex.Message;
                }
            }
        }
    }
}
