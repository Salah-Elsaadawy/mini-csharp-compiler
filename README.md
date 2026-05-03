# MiniLang — lexer and parser

WinForms app in C# for a small grammar called MiniLang. It tokenizes source text and parses it with a handwritten recursive-descent parser. Output: token list, parse tree in a `TreeView`, and success or error messages in a rich text box. There is no interpreter or code generation.

## Behavior

1. Scanner produces a token stream (type, lexeme, line, column; numeric literal value when applicable).
2. Parser consumes that stream and either builds a parse tree or records errors with positions.

Use the compile action in the UI after editing the source. The form ships with example source in the text box.

## Language (current grammar)

- Program: `start {` statement list `}`.
- Statements: `print(id);`, assignment `id = expr;`, `if (cond) { stmts }`, `while (cond) { stmts }`.
- Expressions: `+` / `-` (lower precedence), `*` / `/` (higher), parentheses, integer literals, identifiers.
- Conditions in `if` / `while`: only `expr > expr` and `expr == expr`. The lexer also tokenizes `<=`, `>=`, `<>`, `<`, etc.; the parser does not use those in conditions yet.

## Build

- Windows, .NET Framework 4.7.2, WinForms.
- The layout uses the name `MiniLangCompiler` twice: an outer directory and an inner one that contains the `.csproj`. Open `MiniLangCompiler/MiniLangCompiler/MiniLangCompiler.csproj` in Visual Studio (no `.sln` at repository root). Install the 4.7.2 targeting pack if the IDE reports it missing.

## Files

Paths below are relative to the **inner** project folder `MiniLangCompiler/MiniLangCompiler/` (same name as the outer folder; only the inner one has `Lexer`, `Parser`, and the `.csproj`).

| Path | Purpose |
|------|---------|
| `Lexer/Scanner.cs` | Lexical analysis |
| `Lexer/Token.cs`, `Lexer/TokenType.cs` | Token model |
| `Parser/MiniLangParser.cs` | Grammar, errors, `TreeNode` parse tree |
| `MainForm.cs` | UI wiring |

## Scope

Educational / experimental front end only. Extending evaluation or codegen would be separate work on top of the same lexer and parser.
