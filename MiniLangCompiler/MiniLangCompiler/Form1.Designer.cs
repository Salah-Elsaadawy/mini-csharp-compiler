namespace MiniLangCompiler
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TextBox txtSource;
        private System.Windows.Forms.Button btnScan;
        private System.Windows.Forms.DataGridView dgvTokens;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.txtSource = new System.Windows.Forms.TextBox();
            this.btnScan = new System.Windows.Forms.Button();
            this.dgvTokens = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTokens)).BeginInit();
            this.SuspendLayout();
            // 
            // txtSource
            // 
            this.txtSource.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSource.Location = new System.Drawing.Point(12, 12);
            this.txtSource.Multiline = true;
            this.txtSource.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtSource.WordWrap = false;
            this.txtSource.Font = new System.Drawing.Font("Consolas", 10F);
            this.txtSource.Size = new System.Drawing.Size(755, 150);
            this.txtSource.TabIndex = 0;
            // 
            // btnScan
            // 
            this.btnScan.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnScan.Location = new System.Drawing.Point(692, 168);
            this.btnScan.Name = "btnScan";
            this.btnScan.Size = new System.Drawing.Size(75, 30);
            this.btnScan.TabIndex = 1;
            this.btnScan.Text = "Scan";
            this.btnScan.UseVisualStyleBackColor = true;
            this.btnScan.Click += new System.EventHandler(this.btnScan_Click);
            // 
            // dgvTokens
            // 
            this.dgvTokens.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvTokens.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTokens.Location = new System.Drawing.Point(12, 204);
            this.dgvTokens.Name = "dgvTokens";
            this.dgvTokens.ReadOnly = true;
            this.dgvTokens.RowHeadersVisible = false;
            this.dgvTokens.Size = new System.Drawing.Size(755, 174);
            this.dgvTokens.TabIndex = 2;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(779, 390);
            this.Controls.Add(this.dgvTokens);
            this.Controls.Add(this.btnScan);
            this.Controls.Add(this.txtSource);
            this.Name = "Form1";
            this.Text = "MiniLang Scanner";
            ((System.ComponentModel.ISupportInitialize)(this.dgvTokens)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

            // Configure DataGridView columns after initialization
            InitializeTokenGrid();
        }

        #endregion

        private void InitializeTokenGrid()
        {
            if (this.dgvTokens.Columns.Count > 0)
                return;

            this.dgvTokens.Columns.Add("Idx", "Idx");
            this.dgvTokens.Columns.Add("Type", "Type");
            this.dgvTokens.Columns.Add("Lexeme", "Lexeme");
            this.dgvTokens.Columns.Add("Value", "Value");
            this.dgvTokens.Columns.Add("Line", "Line");
            this.dgvTokens.Columns.Add("Column", "Column");

            this.dgvTokens.Columns[0].Width = 40;
            this.dgvTokens.Columns[1].Width = 120;
            this.dgvTokens.Columns[2].Width = 200;
            this.dgvTokens.Columns[3].Width = 100;
            this.dgvTokens.Columns[4].Width = 60;
            this.dgvTokens.Columns[5].Width = 60;
        }
    }
}

