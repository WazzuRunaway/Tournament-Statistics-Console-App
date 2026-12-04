using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tournament_Statistics_Console_App
{
    internal class Writer
    {
        public Writer() {}

        public void WriteReport(List<string> rawContents, string outputFile)
        {
            using (var writer = new StreamWriter(outputFile))
            {
                if (rawContents is null)
                {
                    writer.WriteLine("Error occured during data processing. Check console logs.");
                    return;
                }

                foreach (var entry in rawContents)
                {
                    writer.WriteLine(entry);
                }
            }
        }
    }
}
