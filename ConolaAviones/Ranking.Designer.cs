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
            System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle cellStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle alternateStyle = new System.Windows.Forms.DataGridViewCellStyle();
            this.rankingGrid = new System.Windows.Forms.DataGridView();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.labelTitle = new System.Windows.Forms.Label();
            this.labelSubtitle = new System.Windows.Forms.Label();
            this.CloseBtn = new System.Windows.Forms.Button();
            this.statusLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.rankingGrid)).BeginInit();
            this.panelHeader.SuspendLayout();
            this.SuspendLayout();
            //
            // rankingGrid
            //
            this.rankingGrid.AllowUserToAddRows = false;
            this.rankingGrid.AllowUserToResizeRows = false;
            alternateStyle.BackColor = System.Drawing.Color.AliceBlue;
            this.rankingGrid.AlternatingRowsDefaultCellStyle = alternateStyle;
            this.rankingGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.rankingGrid.BackgroundColor = System.Drawing.Color.White;
            this.rankingGrid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rankingGrid.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.rankingGrid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = System.Drawing.Color.MidnightBlue;
            headerStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            headerStyle.ForeColor = System.Drawing.Color.White;
            headerStyle.SelectionBackColor = System.Drawing.Color.MidnightBlue;
            headerStyle.SelectionForeColor = System.Drawing.Color.White;
            this.rankingGrid.ColumnHeadersDefaultCellStyle = headerStyle;
            this.rankingGrid.ColumnHeadersHeight = 36;
            this.rankingGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            cellStyle.BackColor = System.Drawing.Color.White;
            cellStyle.Font = new System.Drawing.Font("Segoe UI", 10F);
            cellStyle.ForeColor = System.Drawing.Color.MidnightBlue;
            cellStyle.SelectionBackColor = System.Drawing.Color.LightSteelBlue;
            cellStyle.SelectionForeColor = System.Drawing.Color.MidnightBlue;
            this.rankingGrid.DefaultCellStyle = cellStyle;
            this.rankingGrid.EnableHeadersVisualStyles = false;
            this.rankingGrid.GridColor = System.Drawing.Color.LightSteelBlue;
            this.rankingGrid.Location = new System.Drawing.Point(20, 95);
            this.rankingGrid.MultiSelect = false;
            this.rankingGrid.Name = "rankingGrid";
            this.rankingGrid.ReadOnly = true;
            this.rankingGrid.RowHeadersVisible = false;
            this.rankingGrid.RowTemplate.Height = 30;
            this.rankingGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.rankingGrid.Size = new System.Drawing.Size(560, 350);
            this.rankingGrid.TabIndex = 0;
            //
            // labelTitle
            //
            this.labelTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.labelTitle.ForeColor = System.Drawing.Color.White;
            this.labelTitle.Location = new System.Drawing.Point(0, 12);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(600, 36);
            this.labelTitle.TabIndex = 0;
            this.labelTitle.Text = "Training ranking";
            this.labelTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // labelSubtitle
            //
            this.labelSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.labelSubtitle.ForeColor = System.Drawing.Color.LightSteelBlue;
            this.labelSubtitle.Location = new System.Drawing.Point(0, 48);
            this.labelSubtitle.Name = "labelSubtitle";
            this.labelSubtitle.Size = new System.Drawing.Size(600, 24);
            this.labelSubtitle.TabIndex = 1;
            this.labelSubtitle.Text = "Top 10 Training scores";
            this.labelSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // panelHeader
            //
            this.panelHeader.BackColor = System.Drawing.Color.MidnightBlue;
            this.panelHeader.Controls.Add(this.labelTitle);
            this.panelHeader.Controls.Add(this.labelSubtitle);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(600, 80);
            this.panelHeader.TabIndex = 2;
            //
            // CloseBtn
            //
            this.CloseBtn.BackColor = System.Drawing.Color.White;
            this.CloseBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.CloseBtn.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.CloseBtn.FlatAppearance.BorderColor = System.Drawing.Color.LightSteelBlue;
            this.CloseBtn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.AliceBlue;
            this.CloseBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.CloseBtn.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.CloseBtn.ForeColor = System.Drawing.Color.MidnightBlue;
            this.CloseBtn.Location = new System.Drawing.Point(460, 460);
            this.CloseBtn.Name = "CloseBtn";
            this.CloseBtn.Size = new System.Drawing.Size(120, 38);
            this.CloseBtn.TabIndex = 3;
            this.CloseBtn.Text = "Close";
            this.CloseBtn.UseVisualStyleBackColor = false;
            this.CloseBtn.Click += new System.EventHandler(this.CloseBtn_Click);

            this.statusLabel.BackColor = System.Drawing.Color.White;
            this.statusLabel.ForeColor = System.Drawing.Color.MidnightBlue;
            this.statusLabel.Location = new System.Drawing.Point(20, 139);
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(560, 32);
            this.statusLabel.Text = "No scores yet.";
            this.statusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // Ranking
            //
            this.AcceptButton = this.CloseBtn;
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.CancelButton = this.CloseBtn;
            this.ClientSize = new System.Drawing.Size(600, 515);
            this.Controls.Add(this.CloseBtn);
            this.Controls.Add(this.statusLabel);
            this.Controls.Add(this.rankingGrid);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Ranking";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "AirTrafficSim - Training ranking";
            this.Load += new System.EventHandler(this.Ranking_Load);
            ((System.ComponentModel.ISupportInitialize)(this.rankingGrid)).EndInit();
            this.panelHeader.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView rankingGrid;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Label labelSubtitle;
        private System.Windows.Forms.Button CloseBtn;
        private System.Windows.Forms.Label statusLabel;
    }
}
