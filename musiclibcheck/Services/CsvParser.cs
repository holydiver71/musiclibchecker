using musiclibcheck.Interfaces;

namespace musiclibcheck.Services
{
    public class CsvParser : ICsvParser
    {
        public IEnumerable<MusicAlbum> ParseCsv(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"CSV file not found: {filePath}");

            var albums = new List<MusicAlbum>();
            var lines = File.ReadAllLines(filePath);
            
            foreach (var line in lines.Skip(1)) // Skip header
            {
                var fields = ParseCsvLine(line);
                if (fields.Length == 3)
                {
                    if (int.TryParse(fields[1], out int year))
                    {
                        albums.Add(new MusicAlbum(fields[0], year, fields[2]));
                    }
                }
            }
            
            return albums;
        }

        private string[] ParseCsvLine(string line)
        {
            // Basic CSV parsing for quoted and unquoted fields
            var result = new List<string>();
            bool inQuotes = false;
            var field = "";
            
            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];
                if (c == '"')
                {
                    inQuotes = !inQuotes;
                }
                else if (c == ',' && !inQuotes)
                {
                    result.Add(field.Trim());
                    field = "";
                }
                else
                {
                    field += c;
                }
            }
            result.Add(field.Trim());
            return result.ToArray();
        }
    }
}
