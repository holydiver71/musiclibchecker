using System.IO;
using Xunit;
using musiclibcheck;
using musiclibcheck.Services;

namespace musiclibcheck.Tests
{
    public class DirectoryLibraryScannerTests
    {
        [Fact]
        public void AlbumExists_ReturnsTrueWhenAlbumDirectoryExists()
        {
            // Arrange
            var tempDir = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
            Directory.CreateDirectory(tempDir);
            
            var artistDir = Path.Combine(tempDir, "Iron Maiden");
            Directory.CreateDirectory(artistDir);
            
            var albumDir = Path.Combine(artistDir, "1981. Killers");
            Directory.CreateDirectory(albumDir);

            var fileSystemHelper = new FileSystemHelper();
            var scanner = new DirectoryLibraryScanner(fileSystemHelper);
            var album = new MusicAlbum("Iron Maiden", 1981, "Killers");

            // Act
            var exists = scanner.AlbumExists(album, tempDir);

            // Assert
            Assert.True(exists);

            // Cleanup
            Directory.Delete(tempDir, true);
        }

        [Fact]
        public void AlbumExists_ReturnsFalseWhenAlbumDirectoryDoesNotExist()
        {
            // Arrange
            var tempDir = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
            Directory.CreateDirectory(tempDir);

            var fileSystemHelper = new FileSystemHelper();
            var scanner = new DirectoryLibraryScanner(fileSystemHelper);
            var album = new MusicAlbum("Iron Maiden", 1981, "Killers");

            // Act
            var exists = scanner.AlbumExists(album, tempDir);

            // Assert
            Assert.False(exists);

            // Cleanup
            Directory.Delete(tempDir, true);
        }

        [Fact]
        public void FindMissingAlbums_ReturnsEmptyList_WhenAllAlbumsExist()
        {
            // Arrange
            var tempDir = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
            Directory.CreateDirectory(tempDir);
            
            var artistDir = Path.Combine(tempDir, "Iron Maiden");
            Directory.CreateDirectory(artistDir);
            
            var albumDir = Path.Combine(artistDir, "1981. Killers");
            Directory.CreateDirectory(albumDir);

            var fileSystemHelper = new FileSystemHelper();
            var scanner = new DirectoryLibraryScanner(fileSystemHelper);
            var albums = new List<MusicAlbum> { new MusicAlbum("Iron Maiden", 1981, "Killers") };

            // Act
            var missingAlbums = scanner.FindMissingAlbums(albums, tempDir).ToList();

            // Assert
            Assert.Empty(missingAlbums);

            // Cleanup
            Directory.Delete(tempDir, true);
        }

        [Fact]
        public void FindMissingAlbums_ReturnsMissingAlbums_WhenAlbumsDoNotExist()
        {
            // Arrange
            var tempDir = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
            Directory.CreateDirectory(tempDir);

            var fileSystemHelper = new FileSystemHelper();
            var scanner = new DirectoryLibraryScanner(fileSystemHelper);
            var albums = new List<MusicAlbum> 
            { 
                new MusicAlbum("Iron Maiden", 1981, "Killers"),
                new MusicAlbum("Metallica", 1991, "Metallica")
            };

            // Act
            var missingAlbums = scanner.FindMissingAlbums(albums, tempDir).ToList();

            // Assert
            Assert.Equal(2, missingAlbums.Count);
            Assert.Contains(missingAlbums, a => a.Artist == "Iron Maiden" && a.Title == "Killers");
            Assert.Contains(missingAlbums, a => a.Artist == "Metallica" && a.Title == "Metallica");

            // Cleanup
            Directory.Delete(tempDir, true);
        }
    }
}
