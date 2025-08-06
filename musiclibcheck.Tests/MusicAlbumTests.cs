using Xunit;
using musiclibcheck;

namespace musiclibcheck.Tests
{
    public class MusicAlbumTests
    {
        [Fact]
        public void Constructor_SetsPropertiesCorrectly()
        {
            var album = new MusicAlbum("Artist Name", 1999, "Album Title");
            Assert.Equal("Artist Name", album.Artist);
            Assert.Equal(1999, album.OriginalReleaseYear);
            Assert.Equal("Album Title", album.Title);
        }

        [Fact]
        public void Setters_UpdateProperties()
        {
            var album = new MusicAlbum("Artist", 2000, "Title");
            album.Artist = "New Artist";
            album.OriginalReleaseYear = 2020;
            album.Title = "New Title";
            Assert.Equal("New Artist", album.Artist);
            Assert.Equal(2020, album.OriginalReleaseYear);
            Assert.Equal("New Title", album.Title);
        }
    }
}
