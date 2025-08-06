using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace musiclibcheck
{
    public class MusicAlbumCollection
    {
        public List<MusicAlbum> Albums { get; }

        public MusicAlbumCollection()
        {
            Albums = new List<MusicAlbum>();
        }

        public void LoadFromCsv(string filePath)
        {
            Albums.Clear();
            var lines = File.ReadAllLines(filePath);
            foreach (var line in lines.Skip(1)) // Skip header
            {
                var fields = ParseCsvLine(line);
                if (fields.Length == 3)
                {
                    if (int.TryParse(fields[1], out int year))
                    {
                        Albums.Add(new MusicAlbum(fields[0], year, fields[2]));
                    }
                }
            }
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
        public List<MusicAlbum> FindMissingAlbums(string digitalLibraryPath)
        {
            var missingAlbums = new List<MusicAlbum>();
            
            if (!Directory.Exists(digitalLibraryPath))
            {
                throw new DirectoryNotFoundException($"Digital library path not found: {digitalLibraryPath}");
            }

            foreach (var album in Albums)
            {
                if (!AlbumExistsInLibrary(album, digitalLibraryPath))
                {
                    missingAlbums.Add(album);
                }
            }

            return missingAlbums;
        }

        public bool AlbumExistsInLibrary(MusicAlbum album, string digitalLibraryPath)
        {
            // Sanitize artist and album names for filesystem compatibility
            var sanitizedArtist = SanitizeForFilename(album.Artist);
            var sanitizedTitle = SanitizeForFilename(album.Title);
            
            // Build expected path
            var artistDir = Path.Combine(digitalLibraryPath, sanitizedArtist);
            var expectedAlbumDir = $"{album.OriginalReleaseYear}. {sanitizedTitle}";
            
            // Check if artist directory exists (case-insensitive)
            if (!Directory.Exists(digitalLibraryPath))
                return false;
                
            // Get actual artist directory with case-insensitive search
            var actualArtistDir = Directory.GetDirectories(digitalLibraryPath)
                .FirstOrDefault(dir => string.Equals(Path.GetFileName(dir), sanitizedArtist, StringComparison.OrdinalIgnoreCase));
                
            if (actualArtistDir == null)
                return false;
            
            // Get actual album directory with case-insensitive search
            var actualAlbumDir = Directory.GetDirectories(actualArtistDir)
                .FirstOrDefault(dir => string.Equals(Path.GetFileName(dir), expectedAlbumDir, StringComparison.OrdinalIgnoreCase));
                
            return actualAlbumDir != null;
        }

        private string SanitizeForFilename(string input)
        {
            if (string.IsNullOrEmpty(input))
                return input;

            // Replace illegal filename characters with dashes
            var illegalChars = new char[] { '/', '\\', ':', '*', '?', '"', '<', '>', '|' };
            
            var sanitized = input;
            foreach (var illegalChar in illegalChars)
            {
                sanitized = sanitized.Replace(illegalChar, '-');
            }
            
            return sanitized;
        }

        public string SanitizeForFilenamePublic(string input)
        {
            return SanitizeForFilename(input);
        }

        public int CountExistingAlbums(string digitalLibraryPath)
        {
            if (!Directory.Exists(digitalLibraryPath))
            {
                throw new DirectoryNotFoundException($"Digital library path not found: {digitalLibraryPath}");
            }

            int existingCount = 0;
            foreach (var album in Albums)
            {
                if (AlbumExistsInLibrary(album, digitalLibraryPath))
                {
                    existingCount++;
                }
            }

            return existingCount;
        }
    }
}