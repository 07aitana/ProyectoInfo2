namespace AirTrafficSimForms
{
    partial class GameMessageForm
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
            this.panelHeader = new System.Windows.Forms.Panel();
            this.labelTitle = new System.Windows.Forms.Label();
            this.labelSubtitle = new System.Windows.Forms.Label();
            this.labelText = new System.Windows.Forms.Label();
            this.labelBig = new System.Windows.Forms.Label();
            this.OkBtn = new System.Windows.Forms.Button();
            this.PlayAgainBtn = new System.Windows.Forms.Button();
            this.panelHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // labelTitle
            // 
            this.labelTitle.Font = new System.Drawing.Font("Segoe UI", 32F, System.Drawing.FontStyle.Bold);
            this.labelTitle.ForeColor = System.Drawing.Color.White;
            this.labelTitle.Location = new System.Drawing.Point(0, 18);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(560, 70);
            this.labelTitle.TabIndex = 0;
            this.labelTitle.Text = "TITLE";
            this.labelTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelSubtitle
            // 
            this.labelSubtitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.labelSubtitle.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.labelSubtitle.Location = new System.Drawing.Point(0, 92);
            this.labelSubtitle.Name = "labelSubtitle";
            this.labelSubtitle.Size = new System.Drawing.Size(560, 34);
            this.labelSubtitle.TabIndex = 1;
            this.labelSubtitle.Text = "Subtitle";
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
            this.panelHeader.Size = new System.Drawing.Size(560, 145);
            this.panelHeader.TabIndex = 0;
            // 
            // labelText
            // 
            this.labelText.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.labelText.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(230)))), ((int)(((byte)(245)))));
            this.labelText.Location = new System.Drawing.Point(40, 168);
            this.labelText.Name = "labelText";
            this.labelText.Size = new System.Drawing.Size(480, 300);
            this.labelText.TabIndex = 1;
            this.labelText.Text = "Text";
            // 
            // labelBig
            // 
            this.labelBig.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.labelBig.ForeColor = System.Drawing.Color.MidnightBlue;
            this.labelBig.Location = new System.Drawing.Point(0, 480);
            this.labelBig.Name = "labelBig";
            this.labelBig.Size = new System.Drawing.Size(560, 50);
            this.labelBig.TabIndex = 4;
            this.labelBig.Text = "Big";
            this.labelBig.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // PlayAgainBtn
            // 
            this.PlayAgainBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(38)))), ((int)(((byte)(58)))));
            this.PlayAgainBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.PlayAgainBtn.DialogResult = System.Windows.Forms.DialogResult.Retry;
            this.PlayAgainBtn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(75)))), ((int)(((byte)(110)))));
            this.PlayAgainBtn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(55)))), ((int)(((byte)(85)))));
            this.PlayAgainBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.PlayAgainBtn.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.PlayAgainBtn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(230)))), ((int)(((byte)(245)))));
            this.PlayAgainBtn.Location = new System.Drawing.Point(40, 555);
            this.PlayAgainBtn.Name = "PlayAgainBtn";
            this.PlayAgainBtn.Size = new System.Drawing.Size(225, 46);
            this.PlayAgainBtn.TabIndex = 2;
            this.PlayAgainBtn.Text = "Play again";
            this.PlayAgainBtn.UseVisualStyleBackColor = false;
            // 
            // OkBtn
            // 
            this.OkBtn.BackColor = System.Drawing.Color.MidnightBlue;
            this.OkBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.OkBtn.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.OkBtn.FlatAppearance.BorderSize = 0;
            this.OkBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.OkBtn.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.OkBtn.ForeColor = System.Drawing.Color.White;
            this.OkBtn.Location = new System.Drawing.Point(295, 555);
            this.OkBtn.Name = "OkBtn";
            this.OkBtn.Size = new System.Drawing.Size(225, 46);
            this.OkBtn.TabIndex = 3;
            this.OkBtn.Text = "OK";
            this.OkBtn.UseVisualStyleBackColor = false;
            // 
            // GameMessageForm
            // 
            this.AcceptButton = this.OkBtn;
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(28)))), ((int)(((byte)(44)))));
            this.CancelButton = this.OkBtn;
            this.ClientSize = new System.Drawing.Size(560, 625);
            this.Controls.Add(this.PlayAgainBtn);
            this.Controls.Add(this.OkBtn);
            this.Controls.Add(this.labelBig);
            this.Controls.Add(this.labelText);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "GameMessageForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AirTrafficSim - Training mode";
            this.panelHeader.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Label labelSubtitle;
        private System.Windows.Forms.Label labelText;
        private System.Windows.Forms.Label labelBig;
        private System.Windows.Forms.Button OkBtn;
        private System.Windows.Forms.Button PlayAgainBtn;
    }
}
