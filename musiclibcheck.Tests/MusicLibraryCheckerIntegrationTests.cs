using System.IO;
using Xunit;
using musiclibcheck;
using musiclibcheck.Services;
using musiclibcheck.Interfaces;

namespace musiclibcheck.Tests
{
    public class MusicLibraryCheckerIntegrationTests
    {
        [Fact]
        public void CheckLibrary_ReturnsCorrectReportData()
        {
            // Arrange
            var csvContent = "Artist,\"Original Release Year\",Title\n" +
                             "\"Test Artist\",2001,\"Test Title\"\n" +
                             "Another Artist,1999,Another Title";
            var tempCsvFile = Path.GetTempFileName();
            File.WriteAllText(tempCsvFile, csvContent);

            var tempDir = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
            Directory.CreateDirectory(tempDir);
            
            // Create one existing album
            var artistDir = Path.Combine(tempDir, "Test Artist");
            Directory.CreateDirectory(artistDir);
            var albumDir = Path.Combine(artistDir, "2001. Test Title");
            Directory.CreateDirectory(albumDir);

            IFileSystemHelper fileSystemHelper = new FileSystemHelper();
            ICsvParser csvParser = new CsvParser();
            IAlbumRepository albumRepository = new CsvAlbumRepository(csvParser);
            ILibraryScanner libraryScanner = new DirectoryLibraryScanner(fileSystemHelper);
            IReportGenerator reportGenerator = new TextFileReportGenerator(fileSystemHelper);

            var checker = new MusicLibraryChecker(albumRepository, libraryScanner, reportGenerator);

            // Act
            var reportData = checker.CheckLibrary(tempCsvFile, tempDir);

            // Assert
            Assert.Equal(2, reportData.TotalAlbums);
            Assert.Equal(1, reportData.ExistingAlbums);
            Assert.Equal(1, reportData.MissingAlbums);
            Assert.Equal(50.0, reportData.MatchPercentage);
            Assert.Equal(tempDir, reportData.DigitalLibraryPath);
            Assert.Equal(tempCsvFile, reportData.CsvPath);
            Assert.Single(reportData.MissingAlbumsList);

            // Cleanup
            File.Delete(tempCsvFile);
            Directory.Delete(tempDir, true);
        }

        [Fact]
        public void CheckLibrary_HandlesIllegalCharacters_InArtistAndAlbumNames()
        {
            // Arrange
            var csvContent = "Artist,\"Original Release Year\",Title\n" +
                             "\"AC/DC\",1980,\"Back In Black\"";
            var tempCsvFile = Path.GetTempFileName();
            File.WriteAllText(tempCsvFile, csvContent);

            var tempDir = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
            Directory.CreateDirectory(tempDir);
            
            // Create directory structure with sanitized names (AC-DC instead of AC/DC)
            var artistDir = Path.Combine(tempDir, "AC-DC");
            Directory.CreateDirectory(artistDir);
            var albumDir = Path.Combine(artistDir, "1980. Back In Black");
            Directory.CreateDirectory(albumDir);

            IFileSystemHelper fileSystemHelper = new FileSystemHelper();
            ICsvParser csvParser = new CsvParser();
            IAlbumRepository albumRepository = new CsvAlbumRepository(csvParser);
            ILibraryScanner libraryScanner = new DirectoryLibraryScanner(fileSystemHelper);
            IReportGenerator reportGenerator = new TextFileReportGenerator(fileSystemHelper);

            var checker = new MusicLibraryChecker(albumRepository, libraryScanner, reportGenerator);

            // Act
            var reportData = checker.CheckLibrary(tempCsvFile, tempDir);

            // Assert - Should find the album despite the illegal character in CSV
            Assert.Equal(1, reportData.TotalAlbums);
            Assert.Equal(1, reportData.ExistingAlbums);
            Assert.Equal(0, reportData.MissingAlbums);
            Assert.Equal(100.0, reportData.MatchPercentage);

            // Cleanup
            File.Delete(tempCsvFile);
            Directory.Delete(tempDir, true);
        }

        [Fact]
        public void CheckLibrary_CaseInsensitive_ArtistAndAlbumNames()
        {
            // Arrange
            var csvContent = "Artist,\"Original Release Year\",Title\n" +
                             "\"Iron Maiden\",1981,\"Killers\"";
            var tempCsvFile = Path.GetTempFileName();
            File.WriteAllText(tempCsvFile, csvContent);

            var tempDir = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
            Directory.CreateDirectory(tempDir);
            
            // Create directory structure with different case
            var artistDir = Path.Combine(tempDir, "iron maiden"); // lowercase
            Directory.CreateDirectory(artistDir);
            var albumDir = Path.Combine(artistDir, "1981. killers"); // lowercase
            Directory.CreateDirectory(albumDir);

            IFileSystemHelper fileSystemHelper = new FileSystemHelper();
            ICsvParser csvParser = new CsvParser();
            IAlbumRepository albumRepository = new CsvAlbumRepository(csvParser);
            ILibraryScanner libraryScanner = new DirectoryLibraryScanner(fileSystemHelper);
            IReportGenerator reportGenerator = new TextFileReportGenerator(fileSystemHelper);

            var checker = new MusicLibraryChecker(albumRepository, libraryScanner, reportGenerator);

            // Act
            var reportData = checker.CheckLibrary(tempCsvFile, tempDir);

            // Assert - Should find the album despite case differences
            Assert.Equal(1, reportData.TotalAlbums);
            Assert.Equal(1, reportData.ExistingAlbums);
            Assert.Equal(0, reportData.MissingAlbums);
            Assert.Equal(100.0, reportData.MatchPercentage);

            // Cleanup
            File.Delete(tempCsvFile);
            Directory.Delete(tempDir, true);
        }
    }
}
