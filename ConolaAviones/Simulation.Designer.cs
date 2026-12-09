namespace AirTrafficSimForms
{
    partial class SimulationForm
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
            this.panelAirspace = new System.Windows.Forms.PictureBox();
            this.btnmove = new System.Windows.Forms.Button();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnStop = new System.Windows.Forms.Button();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.btnData = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnUndo = new System.Windows.Forms.Button();
            this.btnHold = new System.Windows.Forms.Button();
            this.btnRestart = new System.Windows.Forms.Button();
            this.ChangeVelocityBtn = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCheck = new System.Windows.Forms.Button();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.labelTitle = new System.Windows.Forms.Label();
            this.btnArrivalSequence = new System.Windows.Forms.Button();
            this.labelSeparation = new System.Windows.Forms.Label();
            this.txtSeparation = new System.Windows.Forms.TextBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.panelAirspace)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.panelHeader.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelAirspace
            // 
            this.panelAirspace.BackColor = System.Drawing.Color.White;
            this.panelAirspace.Location = new System.Drawing.Point(20, 80);
            this.panelAirspace.Name = "panelAirspace";
            this.panelAirspace.Size = new System.Drawing.Size(600, 688);
            this.panelAirspace.TabIndex = 0;
            this.panelAirspace.TabStop = false;
            this.panelAirspace.Paint += new System.Windows.Forms.PaintEventHandler(this.panelAirspace_Paint);
            this.panelAirspace.MouseClick += new System.Windows.Forms.MouseEventHandler(this.panelAirspace_MouseClick);
            // 
            // btnmove
            // 
            this.btnmove.BackColor = System.Drawing.Color.White;
            this.btnmove.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnmove.FlatAppearance.BorderColor = System.Drawing.Color.LightSteelBlue;
            this.btnmove.FlatAppearance.MouseOverBackColor = System.Drawing.Color.AliceBlue;
            this.btnmove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnmove.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnmove.ForeColor = System.Drawing.Color.MidnightBlue;
            this.btnmove.Location = new System.Drawing.Point(15, 124);
            this.btnmove.Name = "btnmove";
            this.btnmove.Size = new System.Drawing.Size(190, 38);
            this.btnmove.TabIndex = 1;
            this.btnmove.Text = "Move one cycle";
            this.btnmove.UseVisualStyleBackColor = false;
            this.btnmove.Click += new System.EventHandler(this.btnmove_Click);
            // 
            // btnStart
            // 
            this.btnStart.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnStart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStart.FlatAppearance.BorderSize = 0;
            this.btnStart.FlatAppearance.MouseOverBackColor = System.Drawing.Color.CornflowerBlue;
            this.btnStart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStart.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnStart.ForeColor = System.Drawing.Color.White;
            this.btnStart.Location = new System.Drawing.Point(15, 32);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(190, 38);
            this.btnStart.TabIndex = 2;
            this.btnStart.Text = "Start";
            this.btnStart.UseVisualStyleBackColor = false;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // btnStop
            // 
            this.btnStop.BackColor = System.Drawing.Color.White;
            this.btnStop.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStop.FlatAppearance.BorderColor = System.Drawing.Color.LightSteelBlue;
            this.btnStop.FlatAppearance.MouseOverBackColor = System.Drawing.Color.AliceBlue;
            this.btnStop.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStop.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnStop.ForeColor = System.Drawing.Color.MidnightBlue;
            this.btnStop.Location = new System.Drawing.Point(15, 78);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(190, 38);
            this.btnStop.TabIndex = 0;
            this.btnStop.Text = "Stop";
            this.btnStop.UseVisualStyleBackColor = false;
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // btnData
            // 
            this.btnData.BackColor = System.Drawing.Color.White;
            this.btnData.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnData.FlatAppearance.BorderColor = System.Drawing.Color.LightSteelBlue;
            this.btnData.FlatAppearance.MouseOverBackColor = System.Drawing.Color.AliceBlue;
            this.btnData.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnData.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnData.ForeColor = System.Drawing.Color.MidnightBlue;
            this.btnData.Location = new System.Drawing.Point(15, 32);
            this.btnData.Name = "btnData";
            this.btnData.Size = new System.Drawing.Size(190, 38);
            this.btnData.TabIndex = 3;
            this.btnData.Text = "Flight data";
            this.btnData.UseVisualStyleBackColor = false;
            this.btnData.Click += new System.EventHandler(this.btnData_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnHold);
            this.groupBox1.Controls.Add(this.btnUndo);
            this.groupBox1.Controls.Add(this.btnRestart);
            this.groupBox1.Controls.Add(this.ChangeVelocityBtn);
            this.groupBox1.Controls.Add(this.btnStart);
            this.groupBox1.Controls.Add(this.btnStop);
            this.groupBox1.Controls.Add(this.btnmove);
            this.groupBox1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.groupBox1.ForeColor = System.Drawing.Color.MidnightBlue;
            this.groupBox1.Location = new System.Drawing.Point(640, 80);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(220, 361);
            this.groupBox1.TabIndex = 4;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Simulation";
            // 
            // btnUndo
            // 
            this.btnUndo.BackColor = System.Drawing.Color.White;
            this.btnUndo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUndo.FlatAppearance.BorderColor = System.Drawing.Color.LightSteelBlue;
            this.btnUndo.FlatAppearance.MouseOverBackColor = System.Drawing.Color.AliceBlue;
            this.btnUndo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUndo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnUndo.ForeColor = System.Drawing.Color.MidnightBlue;
            this.btnUndo.Location = new System.Drawing.Point(15, 216);
            this.btnUndo.Name = "btnUndo";
            this.btnUndo.Size = new System.Drawing.Size(190, 38);
            this.btnUndo.TabIndex = 0;
            this.btnUndo.Text = "Undo";
            this.btnUndo.UseVisualStyleBackColor = false;
            this.btnUndo.Click += new System.EventHandler(this.btnUndo_Click);
            // 
            // btnRestart
            // 
            this.btnRestart.BackColor = System.Drawing.Color.White;
            this.btnRestart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRestart.FlatAppearance.BorderColor = System.Drawing.Color.LightSteelBlue;
            this.btnRestart.FlatAppearance.MouseOverBackColor = System.Drawing.Color.AliceBlue;
            this.btnRestart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRestart.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRestart.ForeColor = System.Drawing.Color.MidnightBlue;
            this.btnRestart.Location = new System.Drawing.Point(15, 170);
            this.btnRestart.Name = "btnRestart";
            this.btnRestart.Size = new System.Drawing.Size(190, 38);
            this.btnRestart.TabIndex = 6;
            this.btnRestart.Text = "Restart";
            this.btnRestart.UseVisualStyleBackColor = false;
            this.btnRestart.Click += new System.EventHandler(this.btnRestart_Click);
            // 
            // ChangeVelocityBtn
            // 
            this.ChangeVelocityBtn.BackColor = System.Drawing.Color.White;
            this.ChangeVelocityBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ChangeVelocityBtn.FlatAppearance.BorderColor = System.Drawing.Color.LightSteelBlue;
            this.ChangeVelocityBtn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.AliceBlue;
            this.ChangeVelocityBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ChangeVelocityBtn.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.ChangeVelocityBtn.ForeColor = System.Drawing.Color.MidnightBlue;
            this.ChangeVelocityBtn.Location = new System.Drawing.Point(15, 262);
            this.ChangeVelocityBtn.Name = "ChangeVelocityBtn";
            this.ChangeVelocityBtn.Size = new System.Drawing.Size(190, 38);
            this.ChangeVelocityBtn.TabIndex = 3;
            this.ChangeVelocityBtn.Text = "Change speed";
            this.ChangeVelocityBtn.UseVisualStyleBackColor = false;
            this.ChangeVelocityBtn.Click += new System.EventHandler(this.ChangeVelocityBtn_Click);
            // 
            // btnHold
            // 
            this.btnHold.BackColor = System.Drawing.Color.White;
            this.btnHold.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHold.FlatAppearance.BorderColor = System.Drawing.Color.LightSteelBlue;
            this.btnHold.FlatAppearance.MouseOverBackColor = System.Drawing.Color.AliceBlue;
            this.btnHold.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHold.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnHold.ForeColor = System.Drawing.Color.MidnightBlue;
            this.btnHold.Location = new System.Drawing.Point(15, 308);
            this.btnHold.Name = "btnHold";
            this.btnHold.Size = new System.Drawing.Size(190, 38);
            this.btnHold.TabIndex = 6;
            this.btnHold.Text = "Hold flight";
            this.btnHold.UseVisualStyleBackColor = false;
            this.btnHold.Click += new System.EventHandler(this.btnHold_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btnSave);
            this.groupBox2.Controls.Add(this.btnCheck);
            this.groupBox2.Controls.Add(this.btnData);
            this.groupBox2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.groupBox2.ForeColor = System.Drawing.Color.MidnightBlue;
            this.groupBox2.Location = new System.Drawing.Point(640, 453);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(220, 177);
            this.groupBox2.TabIndex = 5;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Information";
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.White;
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.FlatAppearance.BorderColor = System.Drawing.Color.LightSteelBlue;
            this.btnSave.FlatAppearance.MouseOverBackColor = System.Drawing.Color.AliceBlue;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.MidnightBlue;
            this.btnSave.Location = new System.Drawing.Point(15, 124);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(190, 38);
            this.btnSave.TabIndex = 6;
            this.btnSave.Text = "Save flights";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCheck
            // 
            this.btnCheck.BackColor = System.Drawing.Color.White;
            this.btnCheck.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCheck.FlatAppearance.BorderColor = System.Drawing.Color.LightSteelBlue;
            this.btnCheck.FlatAppearance.MouseOverBackColor = System.Drawing.Color.AliceBlue;
            this.btnCheck.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCheck.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCheck.ForeColor = System.Drawing.Color.MidnightBlue;
            this.btnCheck.Location = new System.Drawing.Point(15, 78);
            this.btnCheck.Name = "btnCheck";
            this.btnCheck.Size = new System.Drawing.Size(190, 38);
            this.btnCheck.TabIndex = 4;
            this.btnCheck.Text = "Check conflict";
            this.btnCheck.UseVisualStyleBackColor = false;
            this.btnCheck.Click += new System.EventHandler(this.btnCheck_Click);
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.MidnightBlue;
            this.panelHeader.Controls.Add(this.labelTitle);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(880, 60);
            this.panelHeader.TabIndex = 20;
            // 
            // labelTitle
            // 
            this.labelTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.labelTitle.ForeColor = System.Drawing.Color.White;
            this.labelTitle.Location = new System.Drawing.Point(0, 12);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(880, 36);
            this.labelTitle.TabIndex = 0;
            this.labelTitle.Text = "Simulation";
            this.labelTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnArrivalSequence
            // 
            this.btnArrivalSequence.BackColor = System.Drawing.Color.White;
            this.btnArrivalSequence.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnArrivalSequence.FlatAppearance.BorderColor = System.Drawing.Color.LightSteelBlue;
            this.btnArrivalSequence.FlatAppearance.MouseOverBackColor = System.Drawing.Color.AliceBlue;
            this.btnArrivalSequence.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnArrivalSequence.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnArrivalSequence.ForeColor = System.Drawing.Color.MidnightBlue;
            this.btnArrivalSequence.Location = new System.Drawing.Point(15, 72);
            this.btnArrivalSequence.Name = "btnArrivalSequence";
            this.btnArrivalSequence.Size = new System.Drawing.Size(190, 38);
            this.btnArrivalSequence.TabIndex = 7;
            this.btnArrivalSequence.Text = "Arrival sequence";
            this.btnArrivalSequence.UseVisualStyleBackColor = false;
            this.btnArrivalSequence.Click += new System.EventHandler(this.btnArrivalSequence_Click);
            // 
            // labelSeparation
            // 
            this.labelSeparation.AutoSize = true;
            this.labelSeparation.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.labelSeparation.Location = new System.Drawing.Point(15, 33);
            this.labelSeparation.Name = "labelSeparation";
            this.labelSeparation.Size = new System.Drawing.Size(130, 23);
            this.labelSeparation.TabIndex = 8;
            this.labelSeparation.Text = "Separation (min)";
            // 
            // txtSeparation
            // 
            this.txtSeparation.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSeparation.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSeparation.Location = new System.Drawing.Point(150, 30);
            this.txtSeparation.Name = "txtSeparation";
            this.txtSeparation.Size = new System.Drawing.Size(55, 30);
            this.txtSeparation.TabIndex = 9;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.labelSeparation);
            this.groupBox3.Controls.Add(this.txtSeparation);
            this.groupBox3.Controls.Add(this.btnArrivalSequence);
            this.groupBox3.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.groupBox3.ForeColor = System.Drawing.Color.MidnightBlue;
            this.groupBox3.Location = new System.Drawing.Point(640, 642);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(220, 126);
            this.groupBox3.TabIndex = 7;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Arrivals";
            // 
            // SimulationForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(880, 788);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.panelAirspace);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "SimulationForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AirTrafficSim - Simulation";
            ((System.ComponentModel.ISupportInitialize)(this.panelAirspace)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.panelHeader.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.Deactivate += new System.EventHandler(this.SimulationForm_Deactivate);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnmove;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Button btnData;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnCheck;
        private System.Windows.Forms.Button ChangeVelocityBtn;
        private System.Windows.Forms.Button btnRestart;
        private System.Windows.Forms.Button btnUndo;
        private System.Windows.Forms.Button btnHold;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Button btnArrivalSequence;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label labelSeparation;
        private System.Windows.Forms.TextBox txtSeparation;
        private System.Windows.Forms.PictureBox panelAirspace;
    }
}
