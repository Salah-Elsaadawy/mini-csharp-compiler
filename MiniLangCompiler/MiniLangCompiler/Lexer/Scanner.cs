using System;
using System.Collections.Generic;
using System.Text;

namespace MiniLangCompiler.Lexer
{
    /// <summary>
    /// Minimal Scanner for Phase 1 of MiniLang.
    /// Supports a small keyword set, identifiers, positive integer numbers,
    /// a few operators and symbols. Keeps line/column tracking and DFA structure.
    /// </summary>
    public class Scanner
    {
        private readonly string _text;
        private readonly int _length;
        private int _pos; // index of current character in _text, -1 means before start
        private char _current;

        // Keyword map (MiniLang Phase 1)
        private static readonly Dictionary<string, TokenType> _keywords = new Dictionary<string, TokenType>(StringComparer.Ordinal)
        {
            { "start", TokenType.Start },
            { "if", TokenType.If },
            { "while", TokenType.While },
            { "print", TokenType.Print },
        };

        public int Line { get; private set; }
        public int Column { get; private set; }

        /// <summary>
        /// Current character ('\0' if at end of input)
        /// </summary>
        public char Current => _current;

        /// <summary>
        /// True when we have reached the end of the input.
        /// </summary>
        public bool IsAtEnd => _pos >= _length;

        public Scanner(string text)
        {
            _text = text ?? string.Empty;
            _length = _text.Length;
            _pos = -1;
            Line = 1;
            Column = 0;

            // Prime the scanner to point at the first character
            Advance();
        }

        /// <summary>
        /// Advance a single character and update line/column tracking.
        /// Returns the new current character (or '\0' at EOF).
        /// </summary>
        public char Advance()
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

        /// <summary>
        /// Peek at the next character without consuming it. Returns '\0' at EOF.
        /// </summary>
        public char Peek()
        {
            int next = _pos + 1;
            return next < _length ? _text[next] : '\0';
        }

        /// <summary>
        /// Helper to get a debug position string like "line:column".
        /// </summary>
        public string Position => $"{Line}:{(Column == 0 ? 0 : Column)}";

        // Helper character classifiers
        private static bool IsLetter(char c) => char.IsLetter(c) || c == '_';
        private static bool IsDigit(char c) => char.IsDigit(c);

        /// <summary>
        /// Skip whitespace only. (Phase 1 does NOT include comment handling.)
        /// Leaves Current pointing at the first non-whitespace character (or '\0').
        /// </summary>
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

        /// <summary>
        /// Read an identifier or keyword starting at the current character.
        /// Identifier: letter followed by letters/digits.
        /// </summary>
        public Token ReadIdentifierOrKeyword()
        {
            int startLine = Line;
            int startCol = Column;

            var sb = new StringBuilder();
            if (!IsLetter(Current))
            {
                // Shouldn't be called unless current is a letter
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

        /// <summary>
        /// Read a positive integer number literal (no floats, no signs).
        /// </summary>
        public Token ReadNumber()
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

            // If parse fails (very large number) return token with lexeme and no value
            return new Token(TokenType.Number, lexeme, startLine, startCol);
        }

        /// <summary>
        /// Read a symbol/operator token starting at the current character.
        /// Only supports the minimal operator/symbol set for Phase 1.
        /// </summary>
        public Token ReadSymbol()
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
                    if (Peek() == '=') return MakeToken(TokenType.Equals, "==", 2);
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
                    if (Peek() == '=') return MakeToken(TokenType.GreaterOrEqual, ">=", 2);
                    return MakeToken(TokenType.GreaterThan, ">");
                case '<':
                    if (Peek() == '=') return MakeToken(TokenType.LessOrEqual, "<=", 2);
                    if (Peek() == '>') return MakeToken(TokenType.NotEquals, "<>", 2);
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
                    // Unknown/unsupported character for Phase 1
                    Advance();
                    return new Token(TokenType.Error, first.ToString(), startLine, startCol);
            }
        }

        /// <summary>
        /// Main DFA: skip whitespace then dispatch to the correct reader
        /// based on the current character.
        /// </summary>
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
