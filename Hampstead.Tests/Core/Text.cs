using Hampstead.Core.Text;

namespace Hampstead.Tests.Core;

public class Text {
    [Fact]
    public void textSourceTests() {
        Assert.Equal(1, getLinesCount(""));
        Assert.Equal(1, getLinesCount("abc"));
        Assert.Equal(2, getLinesCount("a\nb"));
        Assert.Equal(2, getLinesCount("a\rb"));
        Assert.Equal(2, getLinesCount("a\r\nb"));
        Assert.Equal(2, getLinesCount("abc\n"));
        Assert.Equal(3, getLinesCount("\n\n"));
        Assert.Equal(4, getLinesCount("a\r\nb\nc\rd"));
        Assert.Equal(2, getLinesCount("a\u0085b"));
        Assert.Equal(2, getLinesCount("a\u2028b"));
        Assert.Equal(2, getLinesCount("a\u2029b"));
        Assert.Equal(3, getLinesCount("a\r\n\r\nb"));
    }

    private static int getLinesCount(string text) => getLines(text).Count;
    private static List<TextLine> getLines(string text) => [.. new TextSource(text).linesList];
}
