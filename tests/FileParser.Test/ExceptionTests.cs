using Xunit;

namespace FileParser.Test;

public class ExceptionTests
{
    private readonly string _validPath = "TestFiles" + Path.DirectorySeparatorChar;

    [Fact]
    public void NotSupportedException()
    {
        Assert.Throws<NotSupportedException>(() => new ParsedFile(_validPath + "Sample_file.txt").ToList<DateTime>());
        Assert.Throws<NotSupportedException>(() => ParsedFile.ReadAllGroupsOfLines<DateTime>(_validPath + "Sample_file.txt"));

        IParsedFile parsedFile = new ParsedFile(_validPath + "Sample_file.txt");
        IParsedLine firstParsedLine = parsedFile.NextLine();

        Assert.Throws<NotSupportedException>(() => firstParsedLine.NextElement<char>());
        Assert.Throws<NotSupportedException>(() => ParsedFile.ReadAllGroupsOfLines<char>(_validPath + "Sample_file.txt"));
    }

    [Fact]
    public void FileNotFoundException()
    {
        Assert.Throws<FileNotFoundException>(() => new ParsedFile("Non-existing-file.txt"));
    }

    [Fact]
    public void DirectoryNotFoundException()
    {
        Assert.Throws<DirectoryNotFoundException>(() => new ParsedFile("NonExistingDirectory/Non-existing-file.txt"));
    }

    [Fact]
    public void IOException()
    {
        string fileName = Path.GetTempFileName();
        try
        {
            using (File.Open(fileName, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
            {
                Assert.Throws<IOException>(() => new ParsedFile(fileName));
            }

            Assert.Empty(new ParsedFile(fileName));
        }
        finally
        {
            File.Delete(fileName);
        }
    }

    [Fact]
    public void ArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new ParsedFile(string.Empty));
        Assert.Throws<ArgumentException>(() => new ParsedFile(""));
    }

    [Fact]
    public void ParsingException()
    {
        IParsedFile file = new ParsedFile(_validPath + "Sample_file.txt");

        IParsedLine line = file.NextLine();

        while (!file.Empty)
        {
            line = file.NextLine();
        }

        Assert.Throws<ParsingException>(() => file.NextLine());

        while (!line.Empty)
        {
            line.NextElement<object>();
        }

        Assert.Throws<ParsingException>(() => line.NextElement<object>());

        Queue<string> testQueue = new(new string[] { string.Empty });
        ParsedLine testLine = new(testQueue);
        Assert.Throws<ParsingException>(() => testLine.NextElement<char>());
    }
}
