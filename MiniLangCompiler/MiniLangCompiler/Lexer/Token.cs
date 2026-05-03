using System;

namespace MiniLangCompiler.Lexer
{
    /// <summary>
    /// Represents a token produced by the Scanner.
    /// Immutable value object containing type, original lexeme, optional semantic value and source position.
    /// </summary>
    public class Token
    {
        public TokenType Type { get; }
        public string Lexeme { get; }
        public object Value { get; }
        public int Line { get; }
        public int Column { get; }

        public Token(TokenType type, string lexeme, int line, int column, object value = null)
        {
            Type = type;
            Lexeme = lexeme ?? string.Empty;
            Line = line;
            Column = column;
            Value = value;
        }

        public Token WithValue(object value)
        {
            return new Token(Type, Lexeme, Line, Column, value);
        }

        public override string ToString()
        {
            if (Value != null)
                return $"{Type} '{Lexeme}' ({Value}) at {Line}:{Column}";

            return $"{Type} '{Lexeme}' at {Line}:{Column}";
        }
    }
}
