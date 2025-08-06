using Xunit;
using musiclibcheck.Services;

namespace musiclibcheck.Tests
{
    public class FileSystemHelperTests
    {
        [Fact]
        public void SanitizeForFilename_ReplacesIllegalCharacters()
        {
            // Arrange
            var helper = new FileSystemHelper();
            var input = "AC/DC: Back In Black \"The Album\"";

            // Act
            var result = helper.SanitizeForFilename(input);

            // Assert
            Assert.Equal("AC-DC- Back In Black -The Album-", result);
        }

        [Fact]
        public void SanitizeForFilename_ReturnsNullForNullInput()
        {
            // Arrange
            var helper = new FileSystemHelper();

            // Act
            var result = helper.SanitizeForFilename(null!);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public void SanitizeForFilename_ReturnsEmptyStringForEmptyInput()
        {
            // Arrange
            var helper = new FileSystemHelper();

            // Act
            var result = helper.SanitizeForFilename("");

            // Assert
            Assert.Equal("", result);
        }
    }
}
