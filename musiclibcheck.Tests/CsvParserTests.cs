using System.IO;
using Xunit;
using musiclibcheck;
using musiclibcheck.Services;

namespace musiclibcheck.Tests
{
    public class CsvParserTests
    {
        [Fact]
        public void ParseCsv_LoadsAlbumsCorrectly()
        {
            // Arrange
            var csvContent = "Artist,\"Original Release Year\",Title\n" +
                             "\"Test Artist\",2001,\"Test Title\"\n" +
                             "Another Artist,1999,Another Title";
            var tempFile = Path.GetTempFileName();
            File.WriteAllText(tempFile, csvContent);

            var parser = new CsvParser();

            // Act
            var albums = parser.ParseCsv(tempFile).ToList();

            // Assert
            Assert.Equal(2, albums.Count);
            Assert.Equal("Test Artist", albums[0].Artist);
            Assert.Equal(2001, albums[0].OriginalReleaseYear);
            Assert.Equal("Test Title", albums[0].Title);

            Assert.Equal("Another Artist", albums[1].Artist);
            Assert.Equal(1999, albums[1].OriginalReleaseYear);
            Assert.Equal("Another Title", albums[1].Title);

            // Cleanup
            File.Delete(tempFile);
        }

        [Fact]
        public void ParseCsv_ThrowsFileNotFoundException_WhenFileDoesNotExist()
        {
            var parser = new CsvParser();
            Assert.Throws<FileNotFoundException>(() => parser.ParseCsv("nonexistent.csv"));
        }
    }
}
