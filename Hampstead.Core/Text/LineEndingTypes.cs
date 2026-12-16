namespace Hampstead.Core.Text;

public enum LineEndingTypes {
    None,
    LF,   // \n     - 1
    CR,   // \r     - 1
    CRLF, // \r\n   - 2
    NEL,  // \u0085 - 1
    LS,   // \u2028 - 1
    PS    // \u2029 - 1
}
