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
        public async Task CheckLibraryAsync_ReturnsCorrectReportData()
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

            // Assert
            Assert.Single(missingAlbums);
            Assert.Equal("Metallica", missingAlbums[0].Artist);
            Assert.Equal("Metallica", missingAlbums[0].Title);

            // Cleanup
            Directory.Delete(tempDir, true);
        }

        [Fact]
        public void FindMissingAlbums_ThrowsException_WhenDigitalLibraryPathDoesNotExist()
        {
            // Arrange
            var collection = new MusicAlbumCollection();
            var nonExistentPath = Path.Combine(Path.GetTempPath(), "NonExistentDirectory");

            // Act & Assert
            Assert.Throws<DirectoryNotFoundException>(() => collection.FindMissingAlbums(nonExistentPath));
        }

        [Fact]
        public void CountExistingAlbums_ReturnsCorrectCount_WhenAllAlbumsExist()
        {
            // Arrange
            var tempDir = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
            Directory.CreateDirectory(tempDir);
            
            var artistDir = Path.Combine(tempDir, "Iron Maiden");
            Directory.CreateDirectory(artistDir);
            var albumDir = Path.Combine(artistDir, "1981. Killers");
            Directory.CreateDirectory(albumDir);

            var artistDir2 = Path.Combine(tempDir, "Metallica");
            Directory.CreateDirectory(artistDir2);
            var albumDir2 = Path.Combine(artistDir2, "1991. Metallica");
            Directory.CreateDirectory(albumDir2);

            var collection = new MusicAlbumCollection();
            collection.Albums.Add(new MusicAlbum("Iron Maiden", 1981, "Killers"));
            collection.Albums.Add(new MusicAlbum("Metallica", 1991, "Metallica"));

            // Act
            var existingCount = collection.CountExistingAlbums(tempDir);

            // Assert
            Assert.Equal(2, existingCount);

            // Cleanup
            Directory.Delete(tempDir, true);
        }

        [Fact]
        public void CountExistingAlbums_ReturnsPartialCount_WhenSomeAlbumsExist()
        {
            // Arrange
            var tempDir = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
            Directory.CreateDirectory(tempDir);
            
            // Create only one artist directory with one album
            var artistDir = Path.Combine(tempDir, "Iron Maiden");
            Directory.CreateDirectory(artistDir);
            var albumDir = Path.Combine(artistDir, "1981. Killers");
            Directory.CreateDirectory(albumDir);

            var collection = new MusicAlbumCollection();
            collection.Albums.Add(new MusicAlbum("Iron Maiden", 1981, "Killers"));
            collection.Albums.Add(new MusicAlbum("Metallica", 1991, "Metallica"));

            // Act
            var existingCount = collection.CountExistingAlbums(tempDir);

            // Assert
            Assert.Equal(1, existingCount);

            // Cleanup
            Directory.Delete(tempDir, true);
        }

        [Fact]
        public void CountExistingAlbums_ThrowsException_WhenDigitalLibraryPathDoesNotExist()
        {
            // Arrange
            var collection = new MusicAlbumCollection();
            var nonExistentPath = Path.Combine(Path.GetTempPath(), "NonExistentDirectory");

            // Act & Assert
            Assert.Throws<DirectoryNotFoundException>(() => collection.CountExistingAlbums(nonExistentPath));
        }

        [Fact]
        public void SanitizeForFilenamePublic_ReplacesIllegalCharactersWithDashes()
        {
            // Arrange
            var collection = new MusicAlbumCollection();
            var testCases = new Dictionary<string, string>
            {
                { "AC/DC", "AC-DC" },
                { "Artist:Name", "Artist-Name" },
                { "Album*Title", "Album-Title" },
                { "Band?Name", "Band-Name" },
                { "Title\"With\"Quotes", "Title-With-Quotes" },
                { "Path<>Name", "Path--Name" },
                { "Name|With|Pipes", "Name-With-Pipes" },
                { "Valid Name", "Valid Name" },
                { "", "" }
            };

            foreach (var testCase in testCases)
            {
                // Act
                var result = collection.SanitizeForFilenamePublic(testCase.Key);

                // Assert
                Assert.Equal(testCase.Value, result);
            }
        }

        [Fact]
        public void FindMissingAlbums_HandlesIllegalCharacters_InArtistAndAlbumNames()
        {
            // Arrange
            var tempDir = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
            Directory.CreateDirectory(tempDir);
            
            // Create directory structure with sanitized names (AC-DC instead of AC/DC)
            var artistDir = Path.Combine(tempDir, "AC-DC");
            Directory.CreateDirectory(artistDir);
            var albumDir = Path.Combine(artistDir, "1980. Back In Black");
            Directory.CreateDirectory(albumDir);

            var collection = new MusicAlbumCollection();
            // Add album with illegal character in artist name
            collection.Albums.Add(new MusicAlbum("AC/DC", 1980, "Back In Black"));

            // Act
            var missingAlbums = collection.FindMissingAlbums(tempDir);

            // Assert
            Assert.Empty(missingAlbums); // Should find the album despite the illegal character

            // Cleanup
            Directory.Delete(tempDir, true);
        }

        [Fact]
        public void AlbumExistsInLibrary_CaseInsensitive_ArtistName_ReturnsTrue()
        {
            // Arrange
            var collection = new MusicAlbumCollection();
            var album = new MusicAlbum("Iron Maiden", 1981, "Killers");
            var testDir = Path.Combine(Path.GetTempPath(), $"test_music_{Guid.NewGuid()}");
            
            try
            {
                Directory.CreateDirectory(testDir);
                Directory.CreateDirectory(Path.Combine(testDir, "iron maiden")); // lowercase
                Directory.CreateDirectory(Path.Combine(testDir, "iron maiden", "1981. Killers"));
                
                // Act
                var result = collection.AlbumExistsInLibrary(album, testDir);
                
                // Assert
                Assert.True(result);
            }
            finally
            {
                if (Directory.Exists(testDir))
                    Directory.Delete(testDir, true);
            }
        }
        
        [Fact]
        public void AlbumExistsInLibrary_CaseInsensitive_AlbumTitle_ReturnsTrue()
        {
            // Arrange
            var collection = new MusicAlbumCollection();
            var album = new MusicAlbum("A II Z", 1980, "The Witch Of Berkeley (Live)");
            var testDir = Path.Combine(Path.GetTempPath(), $"test_music_{Guid.NewGuid()}");
            
            try
            {
                Directory.CreateDirectory(testDir);
                Directory.CreateDirectory(Path.Combine(testDir, "A II Z"));
                Directory.CreateDirectory(Path.Combine(testDir, "A II Z", "1980. The Witch of Berkeley (Live)")); // lowercase 'of'
                
                // Act
                var result = collection.AlbumExistsInLibrary(album, testDir);
                
                // Assert
                Assert.True(result);
            }
            finally
            {
                if (Directory.Exists(testDir))
                    Directory.Delete(testDir, true);
            }
        }
        
        [Fact]
        public void AlbumExistsInLibrary_CaseInsensitive_BothArtistAndTitle_ReturnsTrue()
        {
            // Arrange
            var collection = new MusicAlbumCollection();
            var album = new MusicAlbum("Judas Priest", 1980, "British Steel");
            var testDir = Path.Combine(Path.GetTempPath(), $"test_music_{Guid.NewGuid()}");
            
            try
            {
                Directory.CreateDirectory(testDir);
                Directory.CreateDirectory(Path.Combine(testDir, "judas priest")); // lowercase
                Directory.CreateDirectory(Path.Combine(testDir, "judas priest", "1980. british steel")); // lowercase
                
                // Act
                var result = collection.AlbumExistsInLibrary(album, testDir);
                
                // Assert
                Assert.True(result);
            }
            finally
            {
                if (Directory.Exists(testDir))
                    Directory.Delete(testDir, true);
            }
        }
    }
}