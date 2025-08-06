namespace musiclibcheck.Interfaces
{
    public interface ILibraryScanner
    {
        bool AlbumExists(MusicAlbum album, string libraryPath);
        IEnumerable<MusicAlbum> FindMissingAlbums(IEnumerable<MusicAlbum> albums, string libraryPath);
        int CountExistingAlbums(IEnumerable<MusicAlbum> albums, string libraryPath);
    }
}
