namespace MiniLangCompiler.Lexer
{
    public enum TokenType
    {
        Error,
        EndOfFile,

        Identifier,
        Number,

        Start,
        If,
        While,
        Print,

        Assign,
        Plus,
        Minus,
        Asterisk,
        Slash,
        GreaterThan,
        LessThan,
        LessOrEqual,
        GreaterOrEqual,
        NotEquals,
        Equals,

        OpenBrace,
        CloseBrace,
        OpenParen,
        CloseParen,
        Semicolon,
    }
}
