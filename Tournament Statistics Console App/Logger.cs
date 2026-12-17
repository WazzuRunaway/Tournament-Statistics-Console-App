using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tournament_Statistics_Console_App
{
    public class Logger
    {
        static StreamWriter logWirter;

        static Logger()
        {
            string directory = Path.Combine(AppContext.BaseDirectory, "Output");
            Directory.CreateDirectory(directory);

            string path = Path.Combine(directory, "logs.txt");

            logWirter = new StreamWriter(path, append: false)
            { 
                AutoFlush = true 
            };
        }
        public static void Close()
        {
            logWirter.Dispose();
        }
        public static void WriteLine(string line)
        {
            logWirter.WriteLine($"[{DateTime.Now}] {line}");
        }

        public static void WriteLine()
        {
            WriteLine("");
        }
    }
}
