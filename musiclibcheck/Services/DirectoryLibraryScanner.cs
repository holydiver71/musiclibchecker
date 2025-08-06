using musiclibcheck.Interfaces;

namespace musiclibcheck.Services
{
    public class DirectoryLibraryScanner : ILibraryScanner
    {
        private readonly IFileSystemHelper _fileSystemHelper;

        public DirectoryLibraryScanner(IFileSystemHelper fileSystemHelper)
        {
            _fileSystemHelper = fileSystemHelper ?? throw new ArgumentNullException(nameof(fileSystemHelper));
        }

        public bool AlbumExists(MusicAlbum album, string libraryPath)
        {
            if (!_fileSystemHelper.DirectoryExists(libraryPath))
                return false;

            // Sanitize artist and album names for filesystem compatibility
            var sanitizedArtist = _fileSystemHelper.SanitizeForFilename(album.Artist);
            var sanitizedTitle = _fileSystemHelper.SanitizeForFilename(album.Title);
            
            var expectedAlbumDir = $"{album.OriginalReleaseYear}. {sanitizedTitle}";
            
            // Get actual artist directory with case-insensitive search
            var actualArtistDir = _fileSystemHelper.GetDirectories(libraryPath)
                .FirstOrDefault(dir => string.Equals(Path.GetFileName(dir), sanitizedArtist, StringComparison.OrdinalIgnoreCase));
                
            if (actualArtistDir == null)
                return false;
            
            // Get actual album directory with case-insensitive search
            var actualAlbumDir = _fileSystemHelper.GetDirectories(actualArtistDir)
                .FirstOrDefault(dir => string.Equals(Path.GetFileName(dir), expectedAlbumDir, StringComparison.OrdinalIgnoreCase));
                
            return actualAlbumDir != null;
        }

        public IEnumerable<MusicAlbum> FindMissingAlbums(IEnumerable<MusicAlbum> albums, string libraryPath)
        {
            if (!_fileSystemHelper.DirectoryExists(libraryPath))
            {
                throw new DirectoryNotFoundException($"Digital library path not found: {libraryPath}");
            }

            return albums.Where(album => !AlbumExists(album, libraryPath));
        }

        public int CountExistingAlbums(IEnumerable<MusicAlbum> albums, string libraryPath)
        {
            if (!_fileSystemHelper.DirectoryExists(libraryPath))
            {
                throw new DirectoryNotFoundException($"Digital library path not found: {libraryPath}");
            }

            return albums.Count(album => AlbumExists(album, libraryPath));
        }
    }
}
