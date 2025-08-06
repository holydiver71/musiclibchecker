using musiclibcheck.Interfaces;

namespace musiclibcheck.Services
{
    public class MusicLibraryChecker
    {
        private readonly IAlbumRepository _albumRepository;
        private readonly ILibraryScanner _libraryScanner;
        private readonly IReportGenerator _reportGenerator;

        public MusicLibraryChecker(
            IAlbumRepository albumRepository,
            ILibraryScanner libraryScanner,
            IReportGenerator reportGenerator)
        {
            _albumRepository = albumRepository ?? throw new ArgumentNullException(nameof(albumRepository));
            _libraryScanner = libraryScanner ?? throw new ArgumentNullException(nameof(libraryScanner));
            _reportGenerator = reportGenerator ?? throw new ArgumentNullException(nameof(reportGenerator));
        }

        public ReportData CheckLibrary(string csvPath, string digitalLibraryPath)
        {
            // Load albums from CSV
            var albums = _albumRepository.LoadAlbums(csvPath);
            var albumsList = albums.ToList();

            // Find missing albums and get statistics
            var missingAlbums = _libraryScanner.FindMissingAlbums(albumsList, digitalLibraryPath);
            var missingAlbumsList = missingAlbums.ToList();
            var existingAlbumsCount = _libraryScanner.CountExistingAlbums(albumsList, digitalLibraryPath);
            var totalAlbumsInCollection = albumsList.Count;
            var missingAlbumsCount = missingAlbumsList.Count;

            var reportData = new ReportData
            {
                TotalAlbums = totalAlbumsInCollection,
                ExistingAlbums = existingAlbumsCount,
                MissingAlbums = missingAlbumsCount,
                MatchPercentage = existingAlbumsCount * 100.0 / totalAlbumsInCollection,
                DigitalLibraryPath = digitalLibraryPath,
                CsvPath = csvPath,
                ScanDate = DateTime.Now,
                MissingAlbumsList = missingAlbumsList
            };

            return reportData;
        }

        public void GenerateReport(ReportData reportData, string outputPath)
        {
            _reportGenerator.GenerateReport(reportData, outputPath);
        }
    }
}
