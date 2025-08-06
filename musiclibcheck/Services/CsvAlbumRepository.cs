using musiclibcheck.Interfaces;

namespace musiclibcheck.Services
{
    public class CsvAlbumRepository : IAlbumRepository
    {
        private readonly ICsvParser _csvParser;

        public CsvAlbumRepository(ICsvParser csvParser)
        {
            _csvParser = csvParser ?? throw new ArgumentNullException(nameof(csvParser));
        }

        public IEnumerable<MusicAlbum> LoadAlbums(string source)
        {
            return _csvParser.ParseCsv(source);
        }
    }
}
