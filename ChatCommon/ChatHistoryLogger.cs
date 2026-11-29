using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace ChatCommon
{
    /// <summary>
    /// Mesaj geçmişini metin dosyasına yazar.
    /// </summary>
    public class ChatHistoryLogger
    {
        private readonly object _lock = new object();

        public string FilePath { get; private set; }

        public ChatHistoryLogger(string filePath)
        {
            FilePath = filePath;
            string folder = Path.GetDirectoryName(Path.GetFullPath(filePath));
            if (!string.IsNullOrEmpty(folder))
                Directory.CreateDirectory(folder);
        }

        /// <summary>Tek satırı dosyanın sonuna ekler. Hata olursa false döner.</summary>
        public bool Append(string line)
        {
            try
            {
                lock (_lock)
                {
                    File.AppendAllText(FilePath, line + Environment.NewLine, Encoding.UTF8);
                }
                return true;
            }
            catch (IOException)
            {
                return false;
            }
            catch (UnauthorizedAccessException)
            {
                return false;
            }
        }

        /// <summary>Verilen satırları yeni bir dosyaya toplu olarak yazar.</summary>
        public static void SaveAll(string filePath, IEnumerable<string> lines)
        {
            using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                writer.WriteLine("YMH219 Chat - Mesaj geçmişi (" + DateTime.Now.ToString("dd.MM.yyyy HH:mm") + ")");
                writer.WriteLine(new string('-', 50));
                foreach (string line in lines)
                    writer.WriteLine(line);
            }
        }
    }
}
