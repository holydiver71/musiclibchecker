namespace musiclibcheck
{
    public class MusicAlbum
    {
        public string Artist { get; }
        public int OriginalReleaseYear { get; }
        public string Title { get; }

        public MusicAlbum(string artist, int originalReleaseYear, string title)
        {
            Artist = artist ?? throw new ArgumentNullException(nameof(artist));
            OriginalReleaseYear = originalReleaseYear;
            Title = title ?? throw new ArgumentNullException(nameof(title));
        }

        public override bool Equals(object? obj)
        {
            if (obj is not MusicAlbum other) return false;
            return Artist == other.Artist && 
                   OriginalReleaseYear == other.OriginalReleaseYear && 
                   Title == other.Title;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Artist, OriginalReleaseYear, Title);
        }

        public override string ToString()
        {
            return $"{Artist} - {Title} ({OriginalReleaseYear})";
        }
    }
}
