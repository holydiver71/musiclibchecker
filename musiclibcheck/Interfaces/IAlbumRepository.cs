namespace musiclibcheck.Interfaces
{
    public interface IAlbumRepository
    {
        IEnumerable<MusicAlbum> LoadAlbums(string source);
    }
}
