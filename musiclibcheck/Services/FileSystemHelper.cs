using musiclibcheck.Interfaces;

namespace musiclibcheck.Services
{
    public class FileSystemHelper : IFileSystemHelper
    {
        public string SanitizeForFilename(string input)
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

        public bool DirectoryExists(string path)
        {
            return Directory.Exists(path);
        }

        public IEnumerable<string> GetDirectories(string path)
        {
            return Directory.GetDirectories(path);
        }
    }
}
