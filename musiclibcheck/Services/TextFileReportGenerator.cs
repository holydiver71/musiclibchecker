using musiclibcheck.Interfaces;

namespace musiclibcheck.Services
{
    public class TextFileReportGenerator : IReportGenerator
    {
        private readonly IFileSystemHelper _fileSystemHelper;

        public TextFileReportGenerator(IFileSystemHelper fileSystemHelper)
        {
            _fileSystemHelper = fileSystemHelper ?? throw new ArgumentNullException(nameof(fileSystemHelper));
        }

        public void GenerateReport(ReportData reportData, string outputPath)
        {
            // Create summary
            var summary = $"""
                Music Library Check Summary
                ===========================
                
                Collection Analysis:
                - Total albums in CSV collection: {reportData.TotalAlbums}
                - Albums found in digital library: {reportData.ExistingAlbums}
                - Albums missing from digital library: {reportData.MissingAlbums}
                - Match percentage: {reportData.MatchPercentage:F1}%
                
                Digital Library Path: {reportData.DigitalLibraryPath}
                CSV File: {reportData.CsvPath}
                Scan Date: {reportData.ScanDate:yyyy-MM-dd HH:mm:ss}
                """;

            // Write detailed report to file
            using (var writer = new StreamWriter(outputPath))
            {
                writer.WriteLine(summary);
                writer.WriteLine();
                
                if (reportData.MissingAlbums == 0)
                {
                    writer.WriteLine("✓ All albums from the CSV file are present in your digital library!");
                }
                else
                {
                    writer.WriteLine($"Missing Albums Details ({reportData.MissingAlbums} albums):");
                    writer.WriteLine("".PadRight(50, '='));
                    writer.WriteLine();
                    
                    foreach (var album in reportData.MissingAlbumsList)
                    {
                        var missingAlbumInfo = $"Missing: {album.Artist} - {album.Title} ({album.OriginalReleaseYear})";
                        
                        // Sanitize names for filesystem compatibility
                        var sanitizedArtist = _fileSystemHelper.SanitizeForFilename(album.Artist);
                        var sanitizedTitle = _fileSystemHelper.SanitizeForFilename(album.Title);
                        var expectedPathInfo = $"  Expected path: {Path.Combine(reportData.DigitalLibraryPath, sanitizedArtist, $"{album.OriginalReleaseYear}. {sanitizedTitle}")}";
                        
                        writer.WriteLine(missingAlbumInfo);
                        writer.WriteLine(expectedPathInfo);
                        writer.WriteLine();
                    }
                }
            }
        }
    }
}
