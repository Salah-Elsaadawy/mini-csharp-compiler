using System;

namespace MiniLangCompiler.Lexer
{
    /// <summary>
    /// Minimal TokenType enumerations for Phase 1 of MiniLang (as requested).
    /// </summary>
    public enum TokenType
    {
        // Special
        Error,
        EndOfFile,

        // Literals
        Identifier,
        Number,

        // Keywords (MiniLang grammar for Phase 1)
        Start,
        If,
        While,
        Print,

        // Operators
        Assign,     // =
        Plus,       // +
        Minus,      // -
        Asterisk,   // *
        Slash,      // /
        GreaterThan,// >
        LessThan,   // |
        LessOrEqual,// <=
        GreaterOrEqual, // >=
        NotEquals,  // <>
        Equals,     // ==

        // Symbols
        OpenBrace,  // {
        CloseBrace, // }
        OpenParen,  // (
        CloseParen, // )
        Semicolon,  // ;
    }
}
