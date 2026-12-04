using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tournament_Statistics_Console_App
{
    internal class Logger
    {
        static StreamWriter logWirter;
        static Logger()
        {
            string directory = Path.Combine(AppContext.BaseDirectory, "Output");
            Directory.CreateDirectory(directory);

            string path = Path.Combine(directory, "logs.txt");

            logWirter = new StreamWriter(path, append: false)
            { 
                AutoFlush = false 
            };
            Console.SetOut(logWirter);
        }
        public static void WriteLine(string line)
        {
            Console.WriteLine($"[{DateTime.Now}] {line}");
        }

        public static void WriteLine()
        {
            WriteLine("");
        }
    }
}
