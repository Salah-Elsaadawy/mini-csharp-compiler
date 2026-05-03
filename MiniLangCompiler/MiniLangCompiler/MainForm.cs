using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using MiniLangCompiler.Lexer;
using MiniLangCompiler.Parser;

namespace MiniLangCompiler
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            InitializeTokenGrid();

            txtSource.Text =
                "start {\r\n" +
                "  print(x);\r\n" +
                "  x = 123 + 45 * (y - 2);\r\n" +
                "  if (a > b) {\r\n" +
                "    y = 1;\r\n" +
                "  }\r\n" +
                "  while (x == 0) {\r\n" +
                "    x = x + 1;\r\n" +
                "  }\r\n" +
                "}\r\n";
        }

        private void InitializeTokenGrid()
        {
            if (dgvTokens.Columns.Count > 0)
                return;

            dgvTokens.Columns.Add("ColIdx", "#");
            dgvTokens.Columns.Add("ColType", "Token Type");
            dgvTokens.Columns.Add("ColLexeme", "Lexeme");
            dgvTokens.Columns.Add("ColValue", "Value");
            dgvTokens.Columns.Add("ColLine", "Line");
            dgvTokens.Columns.Add("ColColumn", "Column");

            dgvTokens.Columns[0].Width = 40;
            dgvTokens.Columns[1].Width = 130;
            dgvTokens.Columns[2].Width = 160;
            dgvTokens.Columns[3].Width = 90;
            dgvTokens.Columns[4].Width = 50;
            dgvTokens.Columns[5].Width = 60;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            if (splitRoot.Height > splitRoot.Panel2MinSize + 80)
                splitRoot.SplitterDistance = splitRoot.Height - 140;
            if (splitLex.Width > splitLex.Panel1MinSize + 120)
                splitLex.SplitterDistance = (int)(splitLex.Width * 0.55);
        }

        private void btnCompile_Click(object sender, EventArgs e)
        {
            dgvTokens.Rows.Clear();
            tvParseTree.Nodes.Clear();
            rtbParseResult.Clear();

            var scanner = new Scanner(txtSource.Text ?? string.Empty);
            var tokenList = new List<Token>();
            int row = 0;
            Token t;

            do
            {
                t = scanner.GetNextToken();
                tokenList.Add(t);
                string value = t.Value != null ? t.Value.ToString() : string.Empty;
                dgvTokens.Rows.Add(row, t.Type.ToString(), t.Lexeme, value, t.Line, t.Column);
                row++;
            } while (t.Type != TokenType.EndOfFile && t.Type != TokenType.Error);

            if (t.Type == TokenType.Error)
            {
                AppendParseHeader(false);
                AppendColoredLine(Color.DarkRed, $"Scanner error at {t.Line}:{t.Column} — unexpected character or token '{t.Lexeme}'.");
                AppendColoredLine(Color.DarkRed, "Parsing was not run.");
                return;
            }

            var parser = new MiniLangParser(tokenList);
            TreeNode tree;
            bool ok = parser.TryParseWithTree(out tree);

            if (ok)
            {
                AppendParseHeader(true);
                AppendColoredLine(Color.DarkGreen, "The token stream matches the MiniLang grammar.");
                if (tree != null)
                {
                    tvParseTree.Nodes.Add(tree);
                    tvParseTree.ExpandAll();
                }
            }
            else
            {
                AppendParseHeader(false);
                foreach (string err in parser.GetErrors())
                    AppendColoredLine(Color.DarkRed, err);
            }
        }

        private void AppendParseHeader(bool success)
        {
            rtbParseResult.SelectionStart = rtbParseResult.TextLength;
            rtbParseResult.SelectionLength = 0;

            if (success)
            {
                rtbParseResult.SelectionFont = new Font(rtbParseResult.Font, FontStyle.Bold);
                rtbParseResult.SelectionColor = Color.FromArgb(0, 120, 0);
                rtbParseResult.AppendText("✓ SUCCESS\r\n");
            }
            else
            {
                rtbParseResult.SelectionFont = new Font(rtbParseResult.Font, FontStyle.Bold);
                rtbParseResult.SelectionColor = Color.FromArgb(180, 0, 0);
                rtbParseResult.AppendText("✗ FAILURE\r\n");
            }

            rtbParseResult.SelectionFont = rtbParseResult.Font;
            rtbParseResult.SelectionColor = Color.Black;
            rtbParseResult.AppendText("\r\n");
        }

        private void AppendColoredLine(Color color, string text)
        {
            rtbParseResult.SelectionStart = rtbParseResult.TextLength;
            rtbParseResult.SelectionLength = 0;
            rtbParseResult.SelectionColor = color;
            rtbParseResult.AppendText(text + Environment.NewLine);
        }
    }
}
