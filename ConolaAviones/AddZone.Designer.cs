namespace AirTrafficSimForms
{
    partial class AddZoneForm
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
            this.NameBox = new System.Windows.Forms.TextBox();
            this.RadiusBox = new System.Windows.Forms.TextBox();
            this.XBox = new System.Windows.Forms.TextBox();
            this.YBox = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.AddZoneBtn = new System.Windows.Forms.Button();
            this.AutoFillBtn = new System.Windows.Forms.Button();
            this.CloseBtn = new System.Windows.Forms.Button();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.labelTitle = new System.Windows.Forms.Label();
            this.labelSubtitle = new System.Windows.Forms.Label();
            this.panelHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // NameBox
            // 
            this.NameBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.NameBox.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.NameBox.Location = new System.Drawing.Point(40, 138);
            this.NameBox.Name = "NameBox";
            this.NameBox.Size = new System.Drawing.Size(300, 32);
            this.NameBox.TabIndex = 0;
            // 
            // RadiusBox
            // 
            this.RadiusBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.RadiusBox.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.RadiusBox.Location = new System.Drawing.Point(380, 138);
            this.RadiusBox.Name = "RadiusBox";
            this.RadiusBox.Size = new System.Drawing.Size(300, 32);
            this.RadiusBox.TabIndex = 1;
            // 
            // XBox
            // 
            this.XBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.XBox.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.XBox.Location = new System.Drawing.Point(40, 212);
            this.XBox.Name = "XBox";
            this.XBox.Size = new System.Drawing.Size(300, 32);
            this.XBox.TabIndex = 2;
            // 
            // YBox
            // 
            this.YBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.YBox.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.YBox.Location = new System.Drawing.Point(380, 212);
            this.YBox.Name = "YBox";
            this.YBox.Size = new System.Drawing.Size(300, 32);
            this.YBox.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.DimGray;
            this.label1.Location = new System.Drawing.Point(40, 115);
            this.label1.Name = "label1";
            this.label1.TabIndex = 8;
            this.label1.Text = "Zone name";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.DimGray;
            this.label2.Location = new System.Drawing.Point(380, 115);
            this.label2.Name = "label2";
            this.label2.TabIndex = 9;
            this.label2.Text = "Radius (km)";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.DimGray;
            this.label3.Location = new System.Drawing.Point(40, 189);
            this.label3.Name = "label3";
            this.label3.TabIndex = 10;
            this.label3.Text = "Center X";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.DimGray;
            this.label4.Location = new System.Drawing.Point(380, 189);
            this.label4.Name = "label4";
            this.label4.TabIndex = 11;
            this.label4.Text = "Center Y";
            // 
            // AddZoneBtn
            // 
            this.AddZoneBtn.BackColor = System.Drawing.Color.RoyalBlue;
            this.AddZoneBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.AddZoneBtn.FlatAppearance.BorderSize = 0;
            this.AddZoneBtn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.CornflowerBlue;
            this.AddZoneBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.AddZoneBtn.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.AddZoneBtn.ForeColor = System.Drawing.Color.White;
            this.AddZoneBtn.Location = new System.Drawing.Point(40, 277);
            this.AddZoneBtn.Name = "AddZoneBtn";
            this.AddZoneBtn.Size = new System.Drawing.Size(200, 40);
            this.AddZoneBtn.TabIndex = 4;
            this.AddZoneBtn.Text = "Add Zone";
            this.AddZoneBtn.UseVisualStyleBackColor = false;
            this.AddZoneBtn.Click += new System.EventHandler(this.AddZoneBtn_Click);
            // 
            // AutoFillBtn
            // 
            this.AutoFillBtn.BackColor = System.Drawing.Color.White;
            this.AutoFillBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.AutoFillBtn.FlatAppearance.BorderColor = System.Drawing.Color.LightSteelBlue;
            this.AutoFillBtn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.AliceBlue;
            this.AutoFillBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.AutoFillBtn.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.AutoFillBtn.ForeColor = System.Drawing.Color.MidnightBlue;
            this.AutoFillBtn.Location = new System.Drawing.Point(260, 277);
            this.AutoFillBtn.Name = "AutoFillBtn";
            this.AutoFillBtn.Size = new System.Drawing.Size(200, 40);
            this.AutoFillBtn.TabIndex = 5;
            this.AutoFillBtn.Text = "Autofill";
            this.AutoFillBtn.UseVisualStyleBackColor = false;
            this.AutoFillBtn.Click += new System.EventHandler(this.AutoFillBtn_Click);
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
            this.CloseBtn.Location = new System.Drawing.Point(480, 277);
            this.CloseBtn.Name = "CloseBtn";
            this.CloseBtn.Size = new System.Drawing.Size(200, 40);
            this.CloseBtn.TabIndex = 6;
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
            this.labelTitle.Text = "Add zone";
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
            this.labelSubtitle.Text = "Enter the restricted zone data or use Autofill for an example";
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
            // AddZoneForm
            // 
            this.AcceptButton = this.AddZoneBtn;
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.CloseBtn;
            this.ClientSize = new System.Drawing.Size(720, 347);
            this.Controls.Add(this.CloseBtn);
            this.Controls.Add(this.AutoFillBtn);
            this.Controls.Add(this.AddZoneBtn);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.YBox);
            this.Controls.Add(this.XBox);
            this.Controls.Add(this.RadiusBox);
            this.Controls.Add(this.NameBox);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AddZoneForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AirTrafficSim - Add zone";
            this.panelHeader.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox NameBox;
        private System.Windows.Forms.TextBox RadiusBox;
        private System.Windows.Forms.TextBox XBox;
        private System.Windows.Forms.TextBox YBox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button AddZoneBtn;
        private System.Windows.Forms.Button AutoFillBtn;
        private System.Windows.Forms.Button CloseBtn;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Label labelSubtitle;
    }
}
