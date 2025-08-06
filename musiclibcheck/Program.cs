using musiclibcheck;

Console.WriteLine("Loading music album collection...");

var collection = new MusicAlbumCollection();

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

collection.LoadFromCsv(csvPath);
Console.WriteLine($"Loaded {collection.Albums.Count} albums from CSV file.");
Console.WriteLine();

// Find missing albums and get statistics
try
{
    var missingAlbums = collection.FindMissingAlbums(digitalLibraryPath);
    var existingAlbumsCount = collection.CountExistingAlbums(digitalLibraryPath);
    var totalAlbumsInCollection = collection.Albums.Count;
    var missingAlbumsCount = missingAlbums.Count;
    
    // Create summary
    var summary = $"""
        Music Library Check Summary
        ===========================
        
        Collection Analysis:
        - Total albums in CSV collection: {totalAlbumsInCollection}
        - Albums found in digital library: {existingAlbumsCount}
        - Albums missing from digital library: {missingAlbumsCount}
        - Match percentage: {(existingAlbumsCount * 100.0 / totalAlbumsInCollection):F1}%
        
        Digital Library Path: {digitalLibraryPath}
        CSV File: {csvPath}
        Scan Date: {DateTime.Now:yyyy-MM-dd HH:mm:ss}
        """;
    
    // Output summary to console
    Console.WriteLine(summary);
    Console.WriteLine();
    
    // Generate output filename based on current timestamp
    var outputFileName = $"missing_albums.txt";
    var outputPath = Path.Combine(Directory.GetCurrentDirectory(), outputFileName);
    
    // Write detailed report to file
    using (var writer = new StreamWriter(outputPath))
    {
        writer.WriteLine(summary);
        writer.WriteLine();
        
        if (missingAlbumsCount == 0)
        {
            writer.WriteLine("✓ All albums from the CSV file are present in your digital library!");
            Console.WriteLine("✓ All albums from the CSV file are present in your digital library!");
        }
        else
        {
            writer.WriteLine($"Missing Albums Details ({missingAlbumsCount} albums):");
            writer.WriteLine("".PadRight(50, '='));
            writer.WriteLine();
            
            Console.WriteLine($"⚠ Found {missingAlbumsCount} missing album(s) in your digital library:");
            
            foreach (var album in missingAlbums)
            {
                var missingAlbumInfo = $"Missing: {album.Artist} - {album.Title} ({album.OriginalReleaseYear})";
                
                // Sanitize names for filesystem compatibility (same logic as in MusicAlbumCollection)
                var sanitizedArtist = collection.SanitizeForFilenamePublic(album.Artist);
                var sanitizedTitle = collection.SanitizeForFilenamePublic(album.Title);
                var expectedPathInfo = $"  Expected path: {Path.Combine(digitalLibraryPath, sanitizedArtist, $"{album.OriginalReleaseYear}. {sanitizedTitle}")}";
                
                // Write to file only
                writer.WriteLine(missingAlbumInfo);
                writer.WriteLine(expectedPathInfo);
                writer.WriteLine();
            }
        }
    }
    
    Console.WriteLine();
    Console.WriteLine($"📄 Detailed report saved to: {outputPath}");
}
catch (Exception ex)
{
    Console.WriteLine($"Error checking digital library: {ex.Message}");
}