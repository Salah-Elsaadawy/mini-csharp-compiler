using System.Collections.Generic;
using System.Windows.Forms;
using MiniLangCompiler.Lexer;

namespace MiniLangCompiler.Parser
{
    /// <summary>
    /// Recursive predictive (LL) parser for MiniLang Phase 2.
    /// Optional parse-tree capture uses WinForms <see cref="TreeNode"/> for GUI display.
    /// </summary>
    public sealed class MiniLangParser
    {
        private readonly List<Token> _tokens;
        private readonly List<string> _errors = new List<string>();
        private int _index;

        private bool _buildTree;
        private TreeNode _parseTreeRoot;
        private Stack<TreeNode> _treeStack;

        public MiniLangParser(List<Token> tokens)
        {
            _tokens = tokens != null ? new List<Token>(tokens) : new List<Token>();
            NormalizeTrailingEof();
        }

        public List<string> GetErrors() => new List<string>(_errors);

        /// <summary>
        /// Parses a full MiniLang program. Clears errors from any previous call.
        /// </summary>
        public bool Parse()
        {
            _buildTree = false;
            _treeStack = null;
            _parseTreeRoot = null;

            _errors.Clear();
            _index = 0;

            if (_tokens.Count == 0)
            {
                _errors.Add("1:1 No tokens to parse.");
                return false;
            }

            if (!Program())
                return false;

            if (Peek().Type != TokenType.EndOfFile)
                return ReportUnexpectedAfterProgram(Peek());

            return true;
        }

        /// <summary>
        /// Parses the program and, on success, returns a parse tree rooted at <c>Program</c>.
        /// On failure, <paramref name="parseTree"/> is null.
        /// The returned node is a clone suitable for assigning to a <see cref="TreeView"/>.
        /// </summary>
        public bool TryParseWithTree(out TreeNode parseTree)
        {
            parseTree = null;
            _errors.Clear();
            _index = 0;
            _buildTree = true;
            _parseTreeRoot = new TreeNode("Program");
            _treeStack = new Stack<TreeNode>();
            _treeStack.Push(_parseTreeRoot);

            if (_tokens.Count == 0)
            {
                _errors.Add("1:1 No tokens to parse.");
                FinishTreeBuild(false, out parseTree);
                return false;
            }

            bool ok = Program();
            if (ok && Peek().Type != TokenType.EndOfFile)
                ReportUnexpectedAfterProgram(Peek());
            ok = ok && Peek().Type == TokenType.EndOfFile;

            if (ok && _buildTree)
                AddLeafTerminal(Peek());

            if (ok)
                _index++;

            FinishTreeBuild(ok, out parseTree);
            return ok;
        }

        /// <summary>
        /// Detaches a deep clone of the internal tree for the UI and resets parser-only tree state.
        /// </summary>
        private void FinishTreeBuild(bool ok, out TreeNode parseTree)
        {
            parseTree = null;
            if (ok && _parseTreeRoot != null)
                parseTree = (TreeNode)_parseTreeRoot.Clone();

            _buildTree = false;
            _treeStack = null;
            _parseTreeRoot = null;
        }

        /// <summary>
        /// Opens a non-terminal node: creates a child under the current production and makes it current.
        /// </summary>
        private void TreeBegin(string nonTerminalName)
        {
            if (!_buildTree || _treeStack == null || _treeStack.Count == 0)
                return;

            var node = new TreeNode(nonTerminalName);
            _treeStack.Peek().Nodes.Add(node);
            _treeStack.Push(node);
        }

        /// <summary>
        /// Closes the current non-terminal and returns to its parent in the tree stack.
        /// </summary>
        private void TreeEnd()
        {
            if (!_buildTree || _treeStack == null)
                return;
            if (_treeStack.Count > 1)
                _treeStack.Pop();
        }

        /// <summary>
        /// Adds an explicit epsilon leaf for nullable productions.
        /// </summary>
        private void TreeEpsilon()
        {
            if (!_buildTree || _treeStack == null || _treeStack.Count == 0)
                return;
            _treeStack.Peek().Nodes.Add(new TreeNode("\u03B5"));
        }

        /// <summary>
        /// Records a matched token as a leaf under the current non-terminal (or under Program for top-level tokens).
        /// </summary>
        private void AddLeafTerminal(Token t)
        {
            if (!_buildTree || _treeStack == null || _treeStack.Count == 0)
                return;

            string label = t.Type + ": \"" + EscapeForTreeText(t.Lexeme) + "\" @ " + t.Line + ":" + t.Column;
            _treeStack.Peek().Nodes.Add(new TreeNode(label));
        }

        private static string EscapeForTreeText(string lexeme)
        {
            if (string.IsNullOrEmpty(lexeme))
                return lexeme ?? string.Empty;
            return lexeme.Replace("\\", "\\\\").Replace("\"", "\\\"");
        }

        /// <summary>
        /// Consumes the next token if it matches <paramref name="expected"/>; otherwise records an error.
        /// When building a tree, each successful match adds a leaf <see cref="TreeNode"/>.
        /// </summary>
        public bool Match(TokenType expected)
        {
            Token next = Peek();
            if (next.Type == expected)
            {
                _index++;
                AddLeafTerminal(next);
                return true;
            }

            string expectedLex = ExpectedLexemeHint(expected);
            _errors.Add(
                $"{next.Line}:{next.Column} Expected {expectedLex}, found '{next.Lexeme}' ({next.Type}).");
            return false;
        }

        /// <summary>
        /// Program -&gt; StartKeyword OpenBrace StatementList CloseBrace
        /// Tree: Program → [start] [{] [StatementList] [}]
        /// </summary>
        private bool Program()
        {
            if (!Match(TokenType.Start))
                return false;
            if (!Match(TokenType.OpenBrace))
                return false;
            if (!StatementList())
                return false;
            if (!Match(TokenType.CloseBrace))
                return false;
            return true;
        }

        private bool StatementList()
        {
            TreeBegin("StatementList");
            try
            {
                if (!IsStatementStart(Peek().Type))
                {
                    TreeEpsilon();
                    return true;
                }

                if (!Statement())
                    return false;
                return StatementList();
            }
            finally
            {
                TreeEnd();
            }
        }

        private bool Statement()
        {
            TreeBegin("Statement");
            try
            {
                Token t = Peek();
                switch (t.Type)
                {
                    case TokenType.Print:
                        return PrintStatement();
                    case TokenType.Identifier:
                        return AssignmentStatement();
                    case TokenType.If:
                        return IfStatement();
                    case TokenType.While:
                        return WhileStatement();
                    default:
                        _errors.Add(
                            $"{t.Line}:{t.Column} Expected a statement (print, assignment, if, or while); found '{t.Lexeme}' ({t.Type}).");
                        return false;
                }
            }
            finally
            {
                TreeEnd();
            }
        }

        private bool PrintStatement()
        {
            TreeBegin("PrintStatement");
            try
            {
                if (!Match(TokenType.Print))
                    return false;
                if (!Match(TokenType.OpenParen))
                    return false;
                if (!Match(TokenType.Identifier))
                    return false;
                if (!Match(TokenType.CloseParen))
                    return false;
                if (!Match(TokenType.Semicolon))
                    return false;
                return true;
            }
            finally
            {
                TreeEnd();
            }
        }

        private bool AssignmentStatement()
        {
            TreeBegin("AssignmentStatement");
            try
            {
                if (!Match(TokenType.Identifier))
                    return false;
                if (!Match(TokenType.Assign))
                    return false;
                if (!Expression())
                    return false;
                if (!Match(TokenType.Semicolon))
                    return false;
                return true;
            }
            finally
            {
                TreeEnd();
            }
        }

        private bool IfStatement()
        {
            TreeBegin("IfStatement");
            try
            {
                if (!Match(TokenType.If))
                    return false;
                if (!Match(TokenType.OpenParen))
                    return false;
                if (!Condition())
                    return false;
                if (!Match(TokenType.CloseParen))
                    return false;
                if (!Match(TokenType.OpenBrace))
                    return false;
                if (!StatementList())
                    return false;
                if (!Match(TokenType.CloseBrace))
                    return false;
                return true;
            }
            finally
            {
                TreeEnd();
            }
        }

        private bool WhileStatement()
        {
            TreeBegin("WhileStatement");
            try
            {
                if (!Match(TokenType.While))
                    return false;
                if (!Match(TokenType.OpenParen))
                    return false;
                if (!Condition())
                    return false;
                if (!Match(TokenType.CloseParen))
                    return false;
                if (!Match(TokenType.OpenBrace))
                    return false;
                if (!StatementList())
                    return false;
                if (!Match(TokenType.CloseBrace))
                    return false;
                return true;
            }
            finally
            {
                TreeEnd();
            }
        }

        private bool Condition()
        {
            TreeBegin("Condition");
            try
            {
                if (!Expression())
                    return false;

                Token op = Peek();
                if (op.Type == TokenType.GreaterThan)
                {
                    if (!Match(TokenType.GreaterThan))
                        return false;
                    return Expression();
                }

                if (op.Type == TokenType.Equals)
                {
                    if (!Match(TokenType.Equals))
                        return false;
                    return Expression();
                }

                _errors.Add(
                    $"{op.Line}:{op.Column} Expected relational operator ('>' or '==') after left-hand expression; found '{op.Lexeme}' ({op.Type}).");
                return false;
            }
            finally
            {
                TreeEnd();
            }
        }

        private bool Expression()
        {
            TreeBegin("Expression");
            try
            {
                if (!Term())
                    return false;
                return ExpressionTail();
            }
            finally
            {
                TreeEnd();
            }
        }

        private bool ExpressionTail()
        {
            TreeBegin("ExpressionTail");
            try
            {
                Token t = Peek();
                if (t.Type == TokenType.Plus)
                {
                    if (!Match(TokenType.Plus))
                        return false;
                    if (!Term())
                        return false;
                    return ExpressionTail();
                }

                if (t.Type == TokenType.Minus)
                {
                    if (!Match(TokenType.Minus))
                        return false;
                    if (!Term())
                        return false;
                    return ExpressionTail();
                }

                TreeEpsilon();
                return true;
            }
            finally
            {
                TreeEnd();
            }
        }

        private bool Term()
        {
            TreeBegin("Term");
            try
            {
                if (!Factor())
                    return false;
                return TermTail();
            }
            finally
            {
                TreeEnd();
            }
        }

        private bool TermTail()
        {
            TreeBegin("TermTail");
            try
            {
                Token t = Peek();
                if (t.Type == TokenType.Asterisk)
                {
                    if (!Match(TokenType.Asterisk))
                        return false;
                    if (!Factor())
                        return false;
                    return TermTail();
                }

                if (t.Type == TokenType.Slash)
                {
                    if (!Match(TokenType.Slash))
                        return false;
                    if (!Factor())
                        return false;
                    return TermTail();
                }

                TreeEpsilon();
                return true;
            }
            finally
            {
                TreeEnd();
            }
        }

        private bool Factor()
        {
            TreeBegin("Factor");
            try
            {
                Token t = Peek();
                switch (t.Type)
                {
                    case TokenType.Number:
                        return Match(TokenType.Number);
                    case TokenType.Identifier:
                        return Match(TokenType.Identifier);
                    case TokenType.OpenParen:
                        if (!Match(TokenType.OpenParen))
                            return false;
                        if (!Expression())
                            return false;
                        if (!Match(TokenType.CloseParen))
                            return false;
                        return true;
                    default:
                        _errors.Add(
                            $"{t.Line}:{t.Column} Expected number, identifier, or '(' before an expression; found '{t.Lexeme}' ({t.Type}).");
                        return false;
                }
            }
            finally
            {
                TreeEnd();
            }
        }

        private static bool IsStatementStart(TokenType type)
        {
            return type == TokenType.Print
                || type == TokenType.Identifier
                || type == TokenType.If
                || type == TokenType.While;
        }

        private Token Peek()
        {
            if (_index < _tokens.Count)
                return _tokens[_index];
            return LastOrSyntheticEof();
        }

        private void NormalizeTrailingEof()
        {
            if (_tokens.Count == 0)
                return;

            if (_tokens[_tokens.Count - 1].Type != TokenType.EndOfFile)
            {
                Token last = _tokens[_tokens.Count - 1];
                int col = last.Column + last.Lexeme.Length;
                _tokens.Add(new Token(TokenType.EndOfFile, string.Empty, last.Line, col));
            }
        }

        private Token LastOrSyntheticEof()
        {
            if (_tokens.Count == 0)
                return new Token(TokenType.EndOfFile, string.Empty, 1, 1);

            Token last = _tokens[_tokens.Count - 1];
            return last.Type == TokenType.EndOfFile
                ? last
                : new Token(TokenType.EndOfFile, string.Empty, last.Line, last.Column + last.Lexeme.Length);
        }

        private bool ReportUnexpectedAfterProgram(Token t)
        {
            _errors.Add(
                $"{t.Line}:{t.Column} Unexpected token '{t.Lexeme}' ({t.Type}) after end of program; expected end of input.");
            return false;
        }

        private static string ExpectedLexemeHint(TokenType expected)
        {
            switch (expected)
            {
                case TokenType.Start: return "`start`";
                case TokenType.If: return "`if`";
                case TokenType.While: return "`while`";
                case TokenType.Print: return "`print`";
                case TokenType.Identifier: return "an identifier";
                case TokenType.Number: return "a number";
                case TokenType.Assign: return "`=`";
                case TokenType.Plus: return "`+`";
                case TokenType.Minus: return "`-`";
                case TokenType.Asterisk: return "`*`";
                case TokenType.Slash: return "`/`";
                case TokenType.GreaterThan: return "`>`";
                case TokenType.Equals: return "`==`";
                case TokenType.OpenParen: return "`(`";
                case TokenType.CloseParen: return "`)`";
                case TokenType.OpenBrace: return "`{`";
                case TokenType.CloseBrace: return "`}`";
                case TokenType.Semicolon: return "`;`";
                case TokenType.EndOfFile: return "end of file";
                default: return expected.ToString();
            }
        }
    }
}
