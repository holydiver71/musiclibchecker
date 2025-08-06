namespace musiclibcheck.Interfaces
{
    public interface IReportGenerator
    {
        void GenerateReport(ReportData reportData, string outputPath);
    }

    public class ReportData
    {
        public int TotalAlbums { get; set; }
        public int ExistingAlbums { get; set; }
        public int MissingAlbums { get; set; }
        public double MatchPercentage { get; set; }
        public string DigitalLibraryPath { get; set; } = string.Empty;
        public string CsvPath { get; set; } = string.Empty;
        public DateTime ScanDate { get; set; }
        public IEnumerable<MusicAlbum> MissingAlbumsList { get; set; } = Enumerable.Empty<MusicAlbum>();
    }
}
