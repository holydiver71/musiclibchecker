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
        public void Constructor_ThrowsArgumentNullException_WhenArtistIsNull()
        {
            Assert.Throws<ArgumentNullException>(() => new MusicAlbum(null!, 2000, "Title"));
        }

        [Fact]
        public void Constructor_ThrowsArgumentNullException_WhenTitleIsNull()
        {
            Assert.Throws<ArgumentNullException>(() => new MusicAlbum("Artist", 2000, null!));
        }

        [Fact]
        public void Equals_ReturnsTrueForIdenticalAlbums()
        {
            var album1 = new MusicAlbum("Artist", 2000, "Title");
            var album2 = new MusicAlbum("Artist", 2000, "Title");
            Assert.Equal(album1, album2);
        }

        [Fact]
        public void Equals_ReturnsFalseForDifferentAlbums()
        {
            var album1 = new MusicAlbum("Artist", 2000, "Title");
            var album2 = new MusicAlbum("Different Artist", 2000, "Title");
            Assert.NotEqual(album1, album2);
        }

        [Fact]
        public void ToString_ReturnsCorrectFormat()
        {
            var album = new MusicAlbum("Artist Name", 1999, "Album Title");
            Assert.Equal("Artist Name - Album Title (1999)", album.ToString());
        }
    }
}
