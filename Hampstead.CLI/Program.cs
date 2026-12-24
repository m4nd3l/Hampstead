using System.Numerics;
using Hampstead.Core.Diagnostics;
using Hampstead.Core.Lexer;
using Hampstead.Core.Parser.Ast.Expressions;
using Hampstead.Core.Text;
Console.OutputEncoding = System.Text.Encoding.UTF8;
List<string> codes = [
    "\"\"",
    "\"Hello\"",
    "\"Hello\\nWorld\"",
    "\"Quote: \\\"\"",
    "\"\\x41\"",
    "\"\\u0041\"",
    "\"\\U0001F600\"",

    "'A'",
    "'\\n'",
    "'\\\\'",
    "'\\''",

    "$\"\"",
    "$\"Hello\"",
    "$\"{name}\"",
    "$\"{a}{b}{c}\"",
    "$\"Result: {x + y}\"",
    "$\"Nested: {$\"Inner: {x}\"}\"",
    "$\"\\{literal\\}\"",
    
    "\"Unterminated",
    "''",
    "'AB'",
    "'\\q'",
    "\"\\u12\"",
    "$\"Unterminated",
    "$\"Hello {name",
    "0b01010101 + 0o02610 * / 0xFA2 % 42.2 ** 92e4;"
];

foreach (string code in codes) {
    Console.WriteLine($"\n\n CODE: {code} \n\n");
    TextSource text = new(code);
    Lexer lexer = new(text);
    var tokens = lexer.lex();
    tokens.ForEach(Console.WriteLine);
    foreach (Diagnostic diagnostic in lexer.diagnostics.diagnosticsList)
        Console.WriteLine(diagnostic);
}