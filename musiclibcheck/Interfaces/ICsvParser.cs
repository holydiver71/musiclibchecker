namespace musiclibcheck.Interfaces
{
    public interface ICsvParser
    {
        IEnumerable<MusicAlbum> ParseCsv(string filePath);
    }
}
