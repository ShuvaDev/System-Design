using System.Text.Json;

namespace Merkle_Proof_CLI
{
    public class FileUtils
    {
        // Recursively get all files in a directory
        public static List<string> GetFilesInDirectory(string dir)
        {
            return Directory.GetFiles(dir, "*", SearchOption.AllDirectories).OrderBy(f => f).ToList();
        }

        // Read blocks from a text file
        public static List<string> ReadDataBlocks(string filePath)
        {
            return File.ReadAllLines(filePath)
                       .Select(line => line.Trim())
                       .Where(line => line.Length > 0)
                       .ToList();
        }

        // Write JSON to file
        public static void WriteOutputFile(string filePath, object data, bool pretty)
        {
            var options = new JsonSerializerOptions { WriteIndented = pretty };
            string json = JsonSerializer.Serialize(data, options);
            File.WriteAllText(filePath, json);
        }
    }
}
