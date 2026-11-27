using FluentAssertions;
using SecureBox.Components.FileIcon;
using Xunit;

namespace SecureBox.Test;

public class FileIconKindTests
{
    [Theory]
    [InlineData("File", ".kdna", FileIconKind.Secret)]
    [InlineData("File", ".jpg", FileIconKind.Image)]
    [InlineData("File", ".JPG", FileIconKind.Image)]
    [InlineData("File", ".Png", FileIconKind.Image)]
    [InlineData("File", ".pdf", FileIconKind.Pdf)]
    [InlineData("File", ".mp3", FileIconKind.Audio)]
    [InlineData("File", ".zip", FileIconKind.Archive)]
    [InlineData("File", ".pem", FileIconKind.Key)]
    [InlineData("File", ".txt", FileIconKind.Text)]
    [InlineData("File", ".xlsx", FileIconKind.Spreadsheet)]
    public void ChoosesTheKindFromTheExtensionIgnoringCase(string type, string extension, FileIconKind kind)
    {
        FileIcon.GetKind(type, extension).Should().Be(kind);
    }

    [Theory]
    [InlineData(".bin")]
    [InlineData("")]
    [InlineData(null)]
    public void FallsBackToAPlainFileForUnknownExtensions(string? extension)
    {
        FileIcon.GetKind("File", extension).Should().Be(FileIconKind.File);
    }

    [Fact]
    public void FoldersAreFoldersWhateverTheirName()
    {
        FileIcon.GetKind("Folder", ".jpg").Should().Be(FileIconKind.Folder);
    }
}
