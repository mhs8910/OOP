using System;
using System.Collections.Generic;
using System.IO;

namespace SolarManagement
{
    // BASE CLASS for every repository. It holds the shared file code,
    // so the other repositories INHERIT it instead of repeating it.
    public class BaseRepository
    {
        public string FilePath;

        public BaseRepository(string filePath)
        {
            FilePath = filePath;
        }

        // Reads every non-empty line of the file into a list.
        public List<string> ReadLines()
        {
            List<string> lines = new List<string>();

            try
            {
                if (!File.Exists(FilePath))
                {
                    return lines;
                }

                using (StreamReader reader = new StreamReader(FilePath))
                {
                    string line = reader.ReadLine();
                    while (line != null)
                    {
                        if (line != "")
                        {
                            lines.Add(line);
                        }
                        line = reader.ReadLine();
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
                throw;
            }
            return lines;
        }

        // Adds one line at the end of the file.
        public void AppendLine(string line)
        {
            try
            {
                using (StreamWriter writer = new StreamWriter(FilePath, true))
                {
                    writer.WriteLine(line);
                }
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
                throw;
            }
        }

        // Replaces the whole file with the given lines.
        public void WriteLines(List<string> lines)
        {
            try
            {
                using (StreamWriter writer = new StreamWriter(FilePath, false))
                {
                    for (int i = 0; i < lines.Count; i++)
                    {
                        writer.WriteLine(lines[i]);
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
                throw;
            }
        }
    }
}
