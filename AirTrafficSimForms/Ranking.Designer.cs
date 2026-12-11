namespace AirTrafficSimForms
{
    partial class Ranking
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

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
            System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle cellStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle alternateStyle = new System.Windows.Forms.DataGridViewCellStyle();
            this.rankingGrid = new System.Windows.Forms.DataGridView();
            this.CloseBtn = new System.Windows.Forms.Button();
            this.statusLabel = new System.Windows.Forms.Label();
            this.StatsBtn = new System.Windows.Forms.Button();
            this.timerShine = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.rankingGrid)).BeginInit();
            this.SuspendLayout();
            //
            // rankingGrid
            //
            this.rankingGrid.AllowUserToAddRows = false;
            this.rankingGrid.AllowUserToResizeRows = false;
            alternateStyle.BackColor = System.Drawing.Color.FromArgb(30, 24, 48);
            this.rankingGrid.AlternatingRowsDefaultCellStyle = alternateStyle;
            this.rankingGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.rankingGrid.BackgroundColor = System.Drawing.Color.FromArgb(18, 14, 32);
            this.rankingGrid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.rankingGrid.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.rankingGrid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(212, 160, 23);
            headerStyle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            headerStyle.ForeColor = System.Drawing.Color.FromArgb(25, 15, 0);
            headerStyle.SelectionBackColor = System.Drawing.Color.FromArgb(212, 160, 23);
            headerStyle.SelectionForeColor = System.Drawing.Color.FromArgb(25, 15, 0);
            this.rankingGrid.ColumnHeadersDefaultCellStyle = headerStyle;
            this.rankingGrid.ColumnHeadersHeight = 36;
            this.rankingGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            cellStyle.BackColor = System.Drawing.Color.FromArgb(22, 18, 38);
            cellStyle.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            cellStyle.ForeColor = System.Drawing.Color.Gainsboro;
            cellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(70, 55, 20);
            cellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.rankingGrid.DefaultCellStyle = cellStyle;
            this.rankingGrid.EnableHeadersVisualStyles = false;
            this.rankingGrid.GridColor = System.Drawing.Color.FromArgb(80, 62, 20);
            this.rankingGrid.Location = new System.Drawing.Point(20, 345);
            this.rankingGrid.MultiSelect = false;
            this.rankingGrid.Name = "rankingGrid";
            this.rankingGrid.ReadOnly = true;
            this.rankingGrid.RowHeadersVisible = false;
            this.rankingGrid.RowTemplate.Height = 30;
            this.rankingGrid.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.rankingGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.rankingGrid.Size = new System.Drawing.Size(600, 340);
            this.rankingGrid.TabIndex = 0;
            this.rankingGrid.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.rankingGrid_CellDoubleClick);
            //
            // CloseBtn
            //
            this.CloseBtn.BackColor = System.Drawing.Color.FromArgb(18, 14, 32);
            this.CloseBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.CloseBtn.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.CloseBtn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(255, 200, 40);
            this.CloseBtn.FlatAppearance.BorderSize = 2;
            this.CloseBtn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(70, 55, 20);
            this.CloseBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.CloseBtn.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.CloseBtn.ForeColor = System.Drawing.Color.FromArgb(255, 200, 40);
            this.CloseBtn.Location = new System.Drawing.Point(480, 700);
            this.CloseBtn.Name = "CloseBtn";
            this.CloseBtn.Size = new System.Drawing.Size(140, 40);
            this.CloseBtn.TabIndex = 1;
            this.CloseBtn.Text = "CLOSE";
            this.CloseBtn.UseVisualStyleBackColor = false;
            this.CloseBtn.Click += new System.EventHandler(this.CloseBtn_Click);
            //
            // StatsBtn
            //
            this.StatsBtn.BackColor = System.Drawing.Color.FromArgb(212, 160, 23);
            this.StatsBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.StatsBtn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(255, 200, 40);
            this.StatsBtn.FlatAppearance.BorderSize = 2;
            this.StatsBtn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(255, 200, 40);
            this.StatsBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.StatsBtn.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.StatsBtn.ForeColor = System.Drawing.Color.FromArgb(25, 15, 0);
            this.StatsBtn.Location = new System.Drawing.Point(20, 700);
            this.StatsBtn.Name = "StatsBtn";
            this.StatsBtn.Size = new System.Drawing.Size(200, 40);
            this.StatsBtn.TabIndex = 3;
            this.StatsBtn.Text = "\u2605 PLAYER STATS";
            this.StatsBtn.UseVisualStyleBackColor = false;
            this.StatsBtn.Click += new System.EventHandler(this.StatsBtn_Click);
            //
            // statusLabel
            //
            this.statusLabel.BackColor = System.Drawing.Color.FromArgb(18, 14, 32);
            this.statusLabel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.statusLabel.ForeColor = System.Drawing.Color.FromArgb(255, 200, 40);
            this.statusLabel.Location = new System.Drawing.Point(21, 400);
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(598, 40);
            this.statusLabel.TabIndex = 2;
            this.statusLabel.Text = "No scores yet.";
            this.statusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // timerShine
            //
            this.timerShine.Interval = 40;
            this.timerShine.Tick += new System.EventHandler(this.timerShine_Tick);
            //
            // Ranking
            //
            this.AcceptButton = this.CloseBtn;
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(10, 8, 22);
            this.CancelButton = this.CloseBtn;
            this.ClientSize = new System.Drawing.Size(640, 756);
            this.Controls.Add(this.CloseBtn);
            this.Controls.Add(this.StatsBtn);
            this.Controls.Add(this.statusLabel);
            this.Controls.Add(this.rankingGrid);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Ranking";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "AirTrafficSim - Hall of Fame";
            this.Load += new System.EventHandler(this.Ranking_Load);
            this.Shown += new System.EventHandler(this.Ranking_Shown);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.Ranking_Paint);
            ((System.ComponentModel.ISupportInitialize)(this.rankingGrid)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView rankingGrid;
        private System.Windows.Forms.Button CloseBtn;
        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.Timer timerShine;
        private System.Windows.Forms.Button StatsBtn;
    }
}
