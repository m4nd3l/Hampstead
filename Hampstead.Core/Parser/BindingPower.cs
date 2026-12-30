namespace Hampstead.Core.Parser;

public enum BindingPower {
    Default,
    Comma,
    Assignment,
    Logical,
    Relational,
    Additive,
    Multiplicative,
    Exponential,
    Unary,
    Call,
    Member,
    Primary
}
