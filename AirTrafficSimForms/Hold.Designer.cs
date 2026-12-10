namespace AirTrafficSimForms
{
    partial class HoldForm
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
            this.IdBox = new System.Windows.Forms.TextBox();
            this.CyclesBox = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.HoldBtn = new System.Windows.Forms.Button();
            this.CloseBtn = new System.Windows.Forms.Button();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.labelTitle = new System.Windows.Forms.Label();
            this.labelSubtitle = new System.Windows.Forms.Label();
            this.panelHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // IdBox
            // 
            this.IdBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.IdBox.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.IdBox.Location = new System.Drawing.Point(40, 138);
            this.IdBox.Name = "IdBox";
            this.IdBox.Size = new System.Drawing.Size(300, 32);
            this.IdBox.TabIndex = 0;
            this.IdBox.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Box_KeyDown);
            // 
            // CyclesBox
            // 
            this.CyclesBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.CyclesBox.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.CyclesBox.Location = new System.Drawing.Point(380, 138);
            this.CyclesBox.Name = "CyclesBox";
            this.CyclesBox.Size = new System.Drawing.Size(300, 32);
            this.CyclesBox.TabIndex = 1;
            this.CyclesBox.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Box_KeyDown);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.DimGray;
            this.label1.Location = new System.Drawing.Point(40, 115);
            this.label1.Name = "label1";
            this.label1.TabIndex = 8;
            this.label1.Text = "Flight ID";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.DimGray;
            this.label2.Location = new System.Drawing.Point(380, 115);
            this.label2.Name = "label2";
            this.label2.TabIndex = 9;
            this.label2.Text = "Hold (cycles, 1 to 10)";
            // 
            // HoldBtn
            // 
            this.HoldBtn.BackColor = System.Drawing.Color.RoyalBlue;
            this.HoldBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.HoldBtn.FlatAppearance.BorderSize = 0;
            this.HoldBtn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.CornflowerBlue;
            this.HoldBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.HoldBtn.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.HoldBtn.ForeColor = System.Drawing.Color.White;
            this.HoldBtn.Location = new System.Drawing.Point(40, 203);
            this.HoldBtn.Name = "HoldBtn";
            this.HoldBtn.Size = new System.Drawing.Size(200, 40);
            this.HoldBtn.TabIndex = 2;
            this.HoldBtn.Text = "Hold";
            this.HoldBtn.UseVisualStyleBackColor = false;
            this.HoldBtn.Click += new System.EventHandler(this.HoldBtn_Click);
            // 
            // CloseBtn
            // 
            this.CloseBtn.BackColor = System.Drawing.Color.White;
            this.CloseBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.CloseBtn.FlatAppearance.BorderColor = System.Drawing.Color.LightSteelBlue;
            this.CloseBtn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.AliceBlue;
            this.CloseBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.CloseBtn.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.CloseBtn.ForeColor = System.Drawing.Color.MidnightBlue;
            this.CloseBtn.Location = new System.Drawing.Point(480, 203);
            this.CloseBtn.Name = "CloseBtn";
            this.CloseBtn.Size = new System.Drawing.Size(200, 40);
            this.CloseBtn.TabIndex = 3;
            this.CloseBtn.Text = "Close";
            this.CloseBtn.UseVisualStyleBackColor = false;
            this.CloseBtn.Click += new System.EventHandler(this.CloseBtn_Click);
            // 
            // labelTitle
            // 
            this.labelTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.labelTitle.ForeColor = System.Drawing.Color.White;
            this.labelTitle.Location = new System.Drawing.Point(0, 18);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(720, 36);
            this.labelTitle.TabIndex = 0;
            this.labelTitle.Text = "Hold flight";
            this.labelTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelSubtitle
            // 
            this.labelSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.labelSubtitle.ForeColor = System.Drawing.Color.LightSteelBlue;
            this.labelSubtitle.Location = new System.Drawing.Point(0, 54);
            this.labelSubtitle.Name = "labelSubtitle";
            this.labelSubtitle.Size = new System.Drawing.Size(720, 24);
            this.labelSubtitle.TabIndex = 1;
            this.labelSubtitle.Text = "The flight waits in place for some cycles while the others keep moving";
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
            this.panelHeader.Size = new System.Drawing.Size(720, 90);
            this.panelHeader.TabIndex = 20;
            // 
            // HoldForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.CloseBtn;
            this.ClientSize = new System.Drawing.Size(720, 273);
            this.Controls.Add(this.CloseBtn);
            this.Controls.Add(this.HoldBtn);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.CyclesBox);
            this.Controls.Add(this.IdBox);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "HoldForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AirTrafficSim - Hold flight";
            this.panelHeader.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox IdBox;
        private System.Windows.Forms.TextBox CyclesBox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button HoldBtn;
        private System.Windows.Forms.Button CloseBtn;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Label labelSubtitle;
    }
}
