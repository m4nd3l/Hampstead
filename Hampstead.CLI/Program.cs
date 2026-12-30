using Dumpify;
using Hampstead.Core.Diagnostics;
using Hampstead.Core.Lexer;
using Hampstead.Core.Parser;
using Hampstead.Core.Parser.Ast;
using Hampstead.Core.Text;

const string code = """
                    if hello == 10 { hello = 10; hi = 20; }
                    elif (hello == 10) hello = 10;
                    else if hello == 10 { hello = 10; hi = 20; }
                    else { hello = 10; hi = 20; }
                    """;
TextSource source = new(code);
Lexer lexer = new(source);
var tokens = lexer.lex();
Parser parser = new(source);
Ast ast = parser.parse(tokens);
ast.Dump(maxDepth: 64);
foreach (Diagnostic diagnostic in parser.diagnostics.diagnosticsList)
    Console.WriteLine(diagnostic);