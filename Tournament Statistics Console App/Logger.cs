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
        private static readonly TextWriter originalOutput = Console.Out;

        static Logger()
        {
            string directory = Path.Combine(AppContext.BaseDirectory, "Output");
            Directory.CreateDirectory(directory);

            string path = Path.Combine(directory, "logs.txt");

            logWirter = new StreamWriter(path, append: false)
            { 
                AutoFlush = true 
            };
            Console.SetOut(logWirter);
        }
        public static void Close()
        {
            Console.SetOut(originalOutput);
            logWirter.Dispose();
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
