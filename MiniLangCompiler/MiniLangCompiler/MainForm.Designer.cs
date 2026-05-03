namespace MiniLangCompiler
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TextBox txtSource;
        private System.Windows.Forms.Button btnCompile;
        private System.Windows.Forms.SplitContainer splitRoot;
        private System.Windows.Forms.SplitContainer splitLex;
        private System.Windows.Forms.DataGridView dgvTokens;
        private System.Windows.Forms.TreeView tvParseTree;
        private System.Windows.Forms.RichTextBox rtbParseResult;
        private System.Windows.Forms.Label lblSource;
        private System.Windows.Forms.Label lblLexical;
        private System.Windows.Forms.Label lblParseTree;
        private System.Windows.Forms.Label lblParseResult;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblSource = new System.Windows.Forms.Label();
            this.txtSource = new System.Windows.Forms.TextBox();
            this.btnCompile = new System.Windows.Forms.Button();
            this.splitRoot = new System.Windows.Forms.SplitContainer();
            this.splitLex = new System.Windows.Forms.SplitContainer();
            this.lblLexical = new System.Windows.Forms.Label();
            this.dgvTokens = new System.Windows.Forms.DataGridView();
            this.lblParseTree = new System.Windows.Forms.Label();
            this.tvParseTree = new System.Windows.Forms.TreeView();
            this.lblParseResult = new System.Windows.Forms.Label();
            this.rtbParseResult = new System.Windows.Forms.RichTextBox();
            ((System.ComponentModel.ISupportInitialize)(this.splitRoot)).BeginInit();
            this.splitRoot.Panel1.SuspendLayout();
            this.splitRoot.Panel2.SuspendLayout();
            this.splitRoot.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitLex)).BeginInit();
            this.splitLex.Panel1.SuspendLayout();
            this.splitLex.Panel2.SuspendLayout();
            this.splitLex.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTokens)).BeginInit();
            this.SuspendLayout();
            // 
            // lblSource
            // 
            this.lblSource.AutoSize = true;
            this.lblSource.Location = new System.Drawing.Point(12, 9);
            this.lblSource.Name = "lblSource";
            this.lblSource.Size = new System.Drawing.Size(94, 20);
            this.lblSource.TabIndex = 0;
            this.lblSource.Text = "Source code:";
            // 
            // txtSource
            // 
            this.txtSource.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSource.Font = new System.Drawing.Font("Consolas", 10F);
            this.txtSource.Location = new System.Drawing.Point(12, 28);
            this.txtSource.Multiline = true;
            this.txtSource.Name = "txtSource";
            this.txtSource.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtSource.Size = new System.Drawing.Size(976, 120);
            this.txtSource.TabIndex = 1;
            this.txtSource.WordWrap = false;
            // 
            // btnCompile
            // 
            this.btnCompile.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCompile.Location = new System.Drawing.Point(888, 154);
            this.btnCompile.Name = "btnCompile";
            this.btnCompile.Size = new System.Drawing.Size(100, 32);
            this.btnCompile.TabIndex = 2;
            this.btnCompile.Text = "Compile";
            this.btnCompile.UseVisualStyleBackColor = true;
            this.btnCompile.Click += new System.EventHandler(this.btnCompile_Click);
            // 
            // splitRoot
            // 
            this.splitRoot.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.splitRoot.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            this.splitRoot.Location = new System.Drawing.Point(12, 192);
            this.splitRoot.Name = "splitRoot";
            this.splitRoot.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitRoot.Panel1
            // 
            this.splitRoot.Panel1.Controls.Add(this.splitLex);
            this.splitRoot.Panel1MinSize = 120;
            // 
            // splitRoot.Panel2
            // 
            this.splitRoot.Panel2.Controls.Add(this.lblParseResult);
            this.splitRoot.Panel2.Controls.Add(this.rtbParseResult);
            this.splitRoot.Panel2MinSize = 100;
            this.splitRoot.Size = new System.Drawing.Size(976, 406);
            this.splitRoot.SplitterDistance = 260;
            this.splitRoot.TabIndex = 3;
            // 
            // splitLex
            // 
            this.splitLex.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitLex.Location = new System.Drawing.Point(0, 0);
            this.splitLex.Name = "splitLex";
            // 
            // splitLex.Panel1
            // 
            this.splitLex.Panel1.Controls.Add(this.lblLexical);
            this.splitLex.Panel1.Controls.Add(this.dgvTokens);
            this.splitLex.Panel1MinSize = 200;
            // 
            // splitLex.Panel2
            // 
            this.splitLex.Panel2.Controls.Add(this.lblParseTree);
            this.splitLex.Panel2.Controls.Add(this.tvParseTree);
            this.splitLex.Size = new System.Drawing.Size(976, 260);
            this.splitLex.SplitterDistance = 520;
            this.splitLex.TabIndex = 0;
            // 
            // lblLexical
            // 
            this.lblLexical.AutoSize = true;
            this.lblLexical.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblLexical.Location = new System.Drawing.Point(0, 0);
            this.lblLexical.Name = "lblLexical";
            this.lblLexical.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.lblLexical.Size = new System.Drawing.Size(92, 28);
            this.lblLexical.TabIndex = 0;
            this.lblLexical.Text = "Lexical table";
            // 
            // dgvTokens
            // 
            this.dgvTokens.AllowUserToAddRows = false;
            this.dgvTokens.AllowUserToDeleteRows = false;
            this.dgvTokens.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTokens.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTokens.Location = new System.Drawing.Point(0, 0);
            this.dgvTokens.Name = "dgvTokens";
            this.dgvTokens.ReadOnly = true;
            this.dgvTokens.RowHeadersVisible = false;
            this.dgvTokens.RowHeadersWidth = 51;
            this.dgvTokens.Size = new System.Drawing.Size(520, 260);
            this.dgvTokens.TabIndex = 1;
            // 
            // lblParseTree
            // 
            this.lblParseTree.AutoSize = true;
            this.lblParseTree.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblParseTree.Location = new System.Drawing.Point(0, 0);
            this.lblParseTree.Name = "lblParseTree";
            this.lblParseTree.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.lblParseTree.Size = new System.Drawing.Size(73, 28);
            this.lblParseTree.TabIndex = 0;
            this.lblParseTree.Text = "Parse tree";
            // 
            // tvParseTree
            // 
            this.tvParseTree.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tvParseTree.Font = new System.Drawing.Font("Consolas", 9F);
            this.tvParseTree.Location = new System.Drawing.Point(0, 0);
            this.tvParseTree.Name = "tvParseTree";
            this.tvParseTree.Size = new System.Drawing.Size(452, 260);
            this.tvParseTree.TabIndex = 1;
            // 
            // lblParseResult
            // 
            this.lblParseResult.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblParseResult.Location = new System.Drawing.Point(0, 0);
            this.lblParseResult.Name = "lblParseResult";
            this.lblParseResult.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.lblParseResult.Size = new System.Drawing.Size(976, 28);
            this.lblParseResult.TabIndex = 0;
            this.lblParseResult.Text = "Parse result:";
            // 
            // rtbParseResult
            // 
            this.rtbParseResult.BackColor = System.Drawing.SystemColors.Window;
            this.rtbParseResult.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.rtbParseResult.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbParseResult.Font = new System.Drawing.Font("Consolas", 10F);
            this.rtbParseResult.Location = new System.Drawing.Point(0, 0);
            this.rtbParseResult.Name = "rtbParseResult";
            this.rtbParseResult.ReadOnly = true;
            this.rtbParseResult.Size = new System.Drawing.Size(976, 142);
            this.rtbParseResult.TabIndex = 1;
            this.rtbParseResult.Text = "";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 610);
            this.Controls.Add(this.splitRoot);
            this.Controls.Add(this.btnCompile);
            this.Controls.Add(this.txtSource);
            this.Controls.Add(this.lblSource);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(800, 500);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MiniLang Compiler";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.splitRoot.Panel1.ResumeLayout(false);
            this.splitRoot.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitRoot)).EndInit();
            this.splitRoot.ResumeLayout(false);
            this.splitLex.Panel1.ResumeLayout(false);
            this.splitLex.Panel1.PerformLayout();
            this.splitLex.Panel2.ResumeLayout(false);
            this.splitLex.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitLex)).EndInit();
            this.splitLex.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTokens)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
    }
}
