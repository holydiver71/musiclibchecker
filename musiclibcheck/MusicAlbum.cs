namespace musiclibcheck
{
    public class MusicAlbum
    {
        public string Artist { get; set; }
        public int OriginalReleaseYear { get; set; }
        public string Title { get; set; }

        public MusicAlbum(string artist, int originalReleaseYear, string title)
        {
            Artist = artist;
            OriginalReleaseYear = originalReleaseYear;
            Title = title;
        }
    }
}
