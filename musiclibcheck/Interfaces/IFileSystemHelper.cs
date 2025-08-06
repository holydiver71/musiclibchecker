namespace musiclibcheck.Interfaces
{
    public interface IFileSystemHelper
    {
        string SanitizeForFilename(string input);
        bool DirectoryExists(string path);
        IEnumerable<string> GetDirectories(string path);
    }
}
