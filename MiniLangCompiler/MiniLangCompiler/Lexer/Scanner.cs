using System;
using System.Collections.Generic;
using System.Text;

namespace MiniLangCompiler.Lexer
{
    public class Scanner
    {
        private readonly string _text;
        private readonly int _length;
        private int _pos;
        private char _current;

        private static readonly Dictionary<string, TokenType> _keywords = new Dictionary<string, TokenType>(StringComparer.Ordinal)
        {
            { "start", TokenType.Start },
            { "if", TokenType.If },
            { "while", TokenType.While },
            { "print", TokenType.Print },
        };

        private int Line { get; set; }
        private int Column { get; set; }

        private char Current => _current;

        public Scanner(string text)
        {
            _text = text ?? string.Empty;
            _length = _text.Length;
            _pos = -1;
            Line = 1;
            Column = 0;

            Advance();
        }

        private char Advance()
        {
            _pos++;

            if (_pos >= _length)
            {
                _current = '\0';
                return _current;
            }

            _current = _text[_pos];

            if (_current == '\n')
            {
                Line++;
                Column = 0;
            }
            else
            {
                Column++;
            }

            return _current;
        }

        private char PeekNextChar()
        {
            int next = _pos + 1;
            return next < _length ? _text[next] : '\0';
        }

        private static bool IsLetter(char c) => char.IsLetter(c) || c == '_';
        private static bool IsDigit(char c) => char.IsDigit(c);

        private void SkipWhitespace()
        {
            while (true)
            {
                if (Current == '\0')
                    return;

                if (char.IsWhiteSpace(Current))
                {
                    Advance();
                    continue;
                }

                break;
            }
        }

        private Token ReadIdentifierOrKeyword()
        {
            int startLine = Line;
            int startCol = Column;

            var sb = new StringBuilder();
            if (!IsLetter(Current))
            {
                var bad = Current.ToString();
                Advance();
                return new Token(TokenType.Error, bad, startLine, startCol);
            }

            while (IsLetter(Current) || IsDigit(Current))
            {
                sb.Append(Current);
                Advance();
            }

            string lexeme = sb.ToString();
            if (_keywords.TryGetValue(lexeme, out var kw))
                return new Token(kw, lexeme, startLine, startCol);

            return new Token(TokenType.Identifier, lexeme, startLine, startCol);
        }

        private Token ReadNumber()
        {
            int startLine = Line;
            int startCol = Column;

            var sb = new StringBuilder();
            if (!IsDigit(Current))
            {
                var bad = Current.ToString();
                Advance();
                return new Token(TokenType.Error, bad, startLine, startCol);
            }

            while (IsDigit(Current))
            {
                sb.Append(Current);
                Advance();
            }

            string lexeme = sb.ToString();
            if (int.TryParse(lexeme, out int i))
                return new Token(TokenType.Number, lexeme, startLine, startCol, i);

            return new Token(TokenType.Number, lexeme, startLine, startCol);
        }

        private Token ReadSymbol()
        {
            int startLine = Line;
            int startCol = Column;
            char first = Current;

            Token MakeToken(TokenType type, string lexeme, int advanceCount = 1)
            {
                for (int i = 0; i < advanceCount; i++)
                    Advance();
                return new Token(type, lexeme, startLine, startCol);
            }

            switch (first)
            {
                case '=':
                    if (PeekNextChar() == '=') return MakeToken(TokenType.Equals, "==", 2);
                    return MakeToken(TokenType.Assign, "=");
                case '+':
                    return MakeToken(TokenType.Plus, "+");
                case '-':
                    return MakeToken(TokenType.Minus, "-");
                case '*':
                    return MakeToken(TokenType.Asterisk, "*");
                case '/':
                    return MakeToken(TokenType.Slash, "/");
                case '>':
                    if (PeekNextChar() == '=') return MakeToken(TokenType.GreaterOrEqual, ">=", 2);
                    return MakeToken(TokenType.GreaterThan, ">");
                case '<':
                    if (PeekNextChar() == '=') return MakeToken(TokenType.LessOrEqual, "<=", 2);
                    if (PeekNextChar() == '>') return MakeToken(TokenType.NotEquals, "<>", 2);
                    return MakeToken(TokenType.LessThan, "<");
                case '{':
                    return MakeToken(TokenType.OpenBrace, "{");
                case '}':
                    return MakeToken(TokenType.CloseBrace, "}");
                case '(':
                    return MakeToken(TokenType.OpenParen, "(");
                case ')':
                    return MakeToken(TokenType.CloseParen, ")");
                case ';':
                    return MakeToken(TokenType.Semicolon, ";");
                case '\0':
                    return new Token(TokenType.EndOfFile, string.Empty, Line, Column);
                default:
                    Advance();
                    return new Token(TokenType.Error, first.ToString(), startLine, startCol);
            }
        }

        public Token GetNextToken()
        {
            SkipWhitespace();

            if (Current == '\0')
                return new Token(TokenType.EndOfFile, string.Empty, Line, Column);

            if (IsLetter(Current))
                return ReadIdentifierOrKeyword();

            if (IsDigit(Current))
                return ReadNumber();

            return ReadSymbol();
        }
    }
}
