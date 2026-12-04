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
            logWirter = new StreamWriter("logs.txt", append: false) { AutoFlush = true };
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
