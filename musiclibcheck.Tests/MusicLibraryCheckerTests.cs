using System.IO;
using Xunit;
using musiclibcheck;
using musiclibcheck.Services;
using musiclibcheck.Interfaces;

namespace musiclibcheck.Tests
{
    public class MusicLibraryCheckerTests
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
    }
}
