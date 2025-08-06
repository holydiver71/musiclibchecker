using musiclibcheck;
using musiclibcheck.Interfaces;
using musiclibcheck.Services;

Console.WriteLine("Loading music album collection...");

// Check if CSV file path and digital library path are provided as command line arguments
if (args.Length < 2)
{
    Console.WriteLine("Usage: musiclibcheck <csv-file-path> <digital-library-path>");
    Console.WriteLine("Please provide both the path to the CSV file and the digital library path as arguments.");
    Console.WriteLine("Example: musiclibcheck albums.csv /path/to/music/library");
    return;
}

var csvPath = args[0];
var digitalLibraryPath = args[1];

if (!File.Exists(csvPath))
{
    Console.WriteLine($"CSV file not found: {csvPath}");
    return;
}

if (!Directory.Exists(digitalLibraryPath))
{
    Console.WriteLine($"Digital library path not found: {digitalLibraryPath}");
    return;
}

// Set up dependencies using dependency injection pattern
IFileSystemHelper fileSystemHelper = new FileSystemHelper();
ICsvParser csvParser = new CsvParser();
IAlbumRepository albumRepository = new CsvAlbumRepository(csvParser);
ILibraryScanner libraryScanner = new DirectoryLibraryScanner(fileSystemHelper);
IReportGenerator reportGenerator = new TextFileReportGenerator(fileSystemHelper);

var musicLibraryChecker = new MusicLibraryChecker(albumRepository, libraryScanner, reportGenerator);

try
{
    // Perform the library check
    var reportData = musicLibraryChecker.CheckLibrary(csvPath, digitalLibraryPath);
    
    Console.WriteLine($"Loaded {reportData.TotalAlbums} albums from CSV file.");
    Console.WriteLine();
    
    // Create summary for console output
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
    
    // Output summary to console
    Console.WriteLine(summary);
    Console.WriteLine();
    
    // Generate output filename
    var outputFileName = "missing_albums.txt";
    var outputPath = Path.Combine(Directory.GetCurrentDirectory(), outputFileName);
    
    // Generate the detailed report
    musicLibraryChecker.GenerateReport(reportData, outputPath);
    
    if (reportData.MissingAlbums == 0)
    {
        Console.WriteLine("✓ All albums from the CSV file are present in your digital library!");
    }
    else
    {
        Console.WriteLine($"⚠ Found {reportData.MissingAlbums} missing album(s) in your digital library:");
    }
    
    Console.WriteLine();
    Console.WriteLine($"📄 Detailed report saved to: {outputPath}");
}
catch (Exception ex)
{
    Console.WriteLine($"Error checking digital library: {ex.Message}");
}