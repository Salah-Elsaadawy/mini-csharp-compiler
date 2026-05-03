using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MiniLangCompiler.Lexer;

namespace MiniLangCompiler
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // Example starter text
            txtSource.Text = "start {\r\n  print(x);\r\n  x = 123 + 45 * (y - 2);\r\n}\r\n";
        }

        private void btnScan_Click(object sender, EventArgs e)
        {
            dgvTokens.Rows.Clear();

            var scanner = new Scanner(txtSource.Text ?? string.Empty);
            int idx = 0;
            Token t;
            do
            {
                t = scanner.GetNextToken();
                string value = t.Value != null ? t.Value.ToString() : string.Empty;
                dgvTokens.Rows.Add(idx, t.Type.ToString(), t.Lexeme, value, t.Line, t.Column);
                idx++;
            } while (t.Type != TokenType.EndOfFile && t.Type != TokenType.Error);

            if (t.Type == TokenType.Error)
            {
                MessageBox.Show($"Scanner error at {t.Line}:{t.Column} - unexpected '{t.Lexeme}'", "Scanner Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
