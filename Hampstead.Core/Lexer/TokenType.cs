namespace Hampstead.Core.Lexer;

public enum TokenType {
    // Special tokens
    BadToken,                   // Invalid or unrecognized token
    Eof,                        // End of file
    Whitespace,
    Identifier,                 // health, calculate, Vector2

    // Literals
    IntegerLiteral,             // 42
    FloatingPointLiteral,       // 3.14
    StringLiteral,              // "Hello, world!"
    CharLiteral,                // 'A'
    InterpolatedStringStart,    // $"
    InterpolatedStringText,     // Text outside expressions
    InterpolatedStringEnd,      // "

    // Arithmetic operators
    Plus,                       // +
    Minus,                      // -
    Star,                       // *
    Slash,                      // /
    Percent,                    // %
    Power,                      // **

    // Arithmetic assignment operators
    PlusEquals,                 // +=
    MinusEquals,                // -=
    StarEquals,                 // *=
    SlashEquals,                // /=
    PercentEquals,              // %=
    PowerEquals,                // **=

    // Increment and decrement operators
    PlusPlus,                   // ++
    MinusMinus,                 // --

    // Comparison operators
    EqualsEquals,               // ==
    NotEquals,                  // !=
    GreaterThan,                // >
    LessThan,                   // <
    GreaterThanOrEqual,         // >=
    LessThanOrEqual,            // <=

    // Logical operators
    LogicalAnd,                 // &&
    LogicalOr,                  // ||
    LogicalNot,                 // !

    // Bitwise operators
    BitwiseAnd,                 // &
    BitwiseOr,                  // |
    BitwiseXor,                 // ^
    BitwiseNot,                 // ~
    LeftShift,                  // <<
    RightShift,                 // >>
    UnsignedRightShift,         // >>>

    // Bitwise assignment operators
    BitwiseAndEquals,         // &=
    BitwiseOrEquals,          // |=
    BitwiseXorEquals,         // ^=
    LeftShiftEquals,          // <<=
    RightShiftEquals,         // >>=
    UnsignedRightShiftEquals, // >>>=

    // Declaration and assignment operators
    ColonEquals,                // :=
    Equals,                     // =

    // Range operators
    Range,                      // ..
    InclusiveRange,             // ..=

    // Null-handling operators
    NullCoalescing,             // ??
    NullCoalescingEquals,       // ??=
    NullConditional,            // ?.

    // Function and pipeline operators
    FatArrow,                   // =>
    ThinArrow,                  // ->
    Pipeline,                   // |>

    // Punctuation
    QuestionMark,               // ?
    Colon,                      // :
    Dot,                        // .
    Semicolon,                  // ;
    Comma,                      // ,

    // Delimiters
    OpenParenthesis,            // (
    CloseParenthesis,           // )
    OpenBracket,                // [
    CloseBracket,               // ]
    OpenBrace,                  // {
    CloseBrace,                 // }

    // Comments
    SingleLineComment,          // // Single-line comment
    MultilineComment,           // /* Content inside a multiline comment */

    // Conditional keywords
    If,                         // if
    Elif,                       // elif
    Else,                       // else

    // Loop keywords
    While,                      // while
    Do,                         // do
    For,                        // for
    In,                         // in
    Loop,                       // loop

    // Control flow keywords
    Break,                      // break
    Continue,                   // continue
    Return,                     // return
    Is,                         // is

    // Function keywords
    Fn,                         // fn
    Params,                     // params

    // Variable modifier keywords
    Const,                      // const
    Readonly,                   // readonly

    // Structure keywords
    Struct,                     // struct
    Init,                       // init
    New,                        // new
    This,                       // this

    // Access modifier keywords
    Public,                     // public
    Private,                    // private

    // Type conversion keywords
    As,                         // as

    // Logical keywords
    And,                        // and
    Or,                         // or
    Not,                        // not

    // Literal keywords
    True,                       // true
    False,                      // false
    Null,                       // null

    // Signed integer type keywords
    I8,                         // i8
    Byte,                       // byte
    I16,                        // i16
    Short,                      // short
    I32,                        // i32
    Int,                        // int
    I64,                        // i64
    Long,                       // long

    // Unsigned integer type keywords
    U8,                         // u8
    UByte,                      // ubyte
    U16,                        // u16
    UShort,                     // ushort
    U32,                        // u32
    UInt,                       // uint
    U64,                        // u64
    ULong,                      // ulong

    // Floating-point type keywords
    F32,                        // f32
    Float,                      // float
    F64,                        // f64
    Double,                     // double

    // Other fundamental type keywords
    Bool,                       // bool
    Char,                       // char
    String,                     // string
    Void                        // void
}