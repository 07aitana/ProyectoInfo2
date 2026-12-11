namespace AirTrafficSimForms
{
    partial class PlayerStats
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
            this.CloseBtn = new System.Windows.Forms.Button();
            this.timerAnim = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            //
            // CloseBtn
            //
            this.CloseBtn.BackColor = System.Drawing.Color.FromArgb(45, 50, 56);
            this.CloseBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.CloseBtn.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.CloseBtn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(255, 170, 0);
            this.CloseBtn.FlatAppearance.BorderSize = 2;
            this.CloseBtn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(70, 60, 30);
            this.CloseBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.CloseBtn.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.CloseBtn.ForeColor = System.Drawing.Color.FromArgb(255, 170, 0);
            this.CloseBtn.Location = new System.Drawing.Point(480, 606);
            this.CloseBtn.Name = "CloseBtn";
            this.CloseBtn.Size = new System.Drawing.Size(140, 40);
            this.CloseBtn.TabIndex = 0;
            this.CloseBtn.Text = "CLOSE";
            this.CloseBtn.UseVisualStyleBackColor = false;
            //
            // timerAnim
            //
            this.timerAnim.Interval = 30;
            this.timerAnim.Tick += new System.EventHandler(this.timerAnim_Tick);
            //
            // PlayerStats
            //
            this.AcceptButton = this.CloseBtn;
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(34, 38, 44);
            this.CancelButton = this.CloseBtn;
            this.ClientSize = new System.Drawing.Size(640, 662);
            this.Controls.Add(this.CloseBtn);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "PlayerStats";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "AirTrafficSim - Player stats";
            this.Load += new System.EventHandler(this.PlayerStats_Load);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.PlayerStats_Paint);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button CloseBtn;
        private System.Windows.Forms.Timer timerAnim;
    }
}
