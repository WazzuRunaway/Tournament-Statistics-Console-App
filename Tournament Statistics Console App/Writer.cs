using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tournament_Statistics_Console_App
{
    public class Writer
    {
        public Writer() {}

        public void WriteReport(List<string> rawContents, string outputFile)
        {
            string directory = Path.Combine(AppContext.BaseDirectory, "Output");
            Directory.CreateDirectory(directory);

            string path = Path.Combine(directory, outputFile);

            using (var writer = new StreamWriter(path))
            {
                if (rawContents is null)
                {
                    writer.WriteLine("Error occured during data processing. Check the console logs.");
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
