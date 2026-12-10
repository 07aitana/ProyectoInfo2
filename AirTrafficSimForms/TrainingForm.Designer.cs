namespace AirTrafficSimForms
{
    partial class TrainingForm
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
            this.groupDifficulty = new System.Windows.Forms.GroupBox();
            this.rbEasy = new System.Windows.Forms.RadioButton();
            this.rbNormal = new System.Windows.Forms.RadioButton();
            this.rbHard = new System.Windows.Forms.RadioButton();
            this.groupFlights = new System.Windows.Forms.GroupBox();
            this.flightsGrid = new System.Windows.Forms.DataGridView();
            this.labelOrders = new System.Windows.Forms.Label();
            this.groupGame = new System.Windows.Forms.GroupBox();
            this.btnLoad = new System.Windows.Forms.Button();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnPause = new System.Windows.Forms.Button();
            this.groupScore = new System.Windows.Forms.GroupBox();
            this.labelScore = new System.Windows.Forms.Label();
            this.labelAlarms = new System.Windows.Forms.Label();
            this.labelCycles = new System.Windows.Forms.Label();
            this.labelWaiting = new System.Windows.Forms.Label();
            this.labelHelp = new System.Windows.Forms.Label();
            this.labelStatus = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.labelTitle = new System.Windows.Forms.Label();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.timerExplosion = new System.Windows.Forms.Timer(this.components);
            this.groupDifficulty.SuspendLayout();
            this.groupFlights.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.flightsGrid)).BeginInit();
            this.groupGame.SuspendLayout();
            this.groupScore.SuspendLayout();
            this.panelHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupDifficulty
            // 
            this.groupDifficulty.Controls.Add(this.rbHard);
            this.groupDifficulty.Controls.Add(this.rbNormal);
            this.groupDifficulty.Controls.Add(this.rbEasy);
            this.groupDifficulty.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.groupDifficulty.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(170)))), ((int)(((byte)(220)))));
            this.groupDifficulty.Location = new System.Drawing.Point(640, 80);
            this.groupDifficulty.Name = "groupDifficulty";
            this.groupDifficulty.Size = new System.Drawing.Size(220, 110);
            this.groupDifficulty.TabIndex = 6;
            this.groupDifficulty.TabStop = false;
            this.groupDifficulty.Text = "Difficulty";
            // 
            // rbEasy
            // 
            this.rbEasy.AutoSize = true;
            this.rbEasy.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbEasy.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.rbEasy.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(230)))), ((int)(((byte)(245)))));
            this.rbEasy.Location = new System.Drawing.Point(15, 28);
            this.rbEasy.Name = "rbEasy";
            this.rbEasy.TabIndex = 0;
            this.rbEasy.Text = "Easy";
            this.rbEasy.UseVisualStyleBackColor = true;
            this.rbEasy.CheckedChanged += new System.EventHandler(this.rbDifficulty_CheckedChanged);
            // 
            // rbNormal
            // 
            this.rbNormal.AutoSize = true;
            this.rbNormal.Checked = true;
            this.rbNormal.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbNormal.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.rbNormal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(230)))), ((int)(((byte)(245)))));
            this.rbNormal.Location = new System.Drawing.Point(15, 53);
            this.rbNormal.Name = "rbNormal";
            this.rbNormal.TabIndex = 1;
            this.rbNormal.TabStop = true;
            this.rbNormal.Text = "Normal";
            this.rbNormal.UseVisualStyleBackColor = true;
            this.rbNormal.CheckedChanged += new System.EventHandler(this.rbDifficulty_CheckedChanged);
            // 
            // rbHard
            // 
            this.rbHard.AutoSize = true;
            this.rbHard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbHard.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.rbHard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(230)))), ((int)(((byte)(245)))));
            this.rbHard.Location = new System.Drawing.Point(15, 78);
            this.rbHard.Name = "rbHard";
            this.rbHard.TabIndex = 2;
            this.rbHard.Text = "Hard";
            this.rbHard.UseVisualStyleBackColor = true;
            this.rbHard.CheckedChanged += new System.EventHandler(this.rbDifficulty_CheckedChanged);
            // 
            // labelOrders
            // 
            this.labelOrders.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.labelOrders.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(230)))), ((int)(((byte)(245)))));
            this.labelOrders.Location = new System.Drawing.Point(15, 156);
            this.labelOrders.Name = "labelOrders";
            this.labelOrders.Size = new System.Drawing.Size(190, 26);
            this.labelOrders.TabIndex = 4;
            this.labelOrders.Text = "Orders: 0";
            // 
            // groupFlights
            // 
            this.groupFlights.Controls.Add(this.flightsGrid);
            this.groupFlights.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.groupFlights.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(170)))), ((int)(((byte)(220)))));
            this.groupFlights.Location = new System.Drawing.Point(880, 80);
            this.groupFlights.Name = "groupFlights";
            this.groupFlights.Size = new System.Drawing.Size(300, 480);
            this.groupFlights.TabIndex = 7;
            this.groupFlights.TabStop = false;
            this.groupFlights.Text = "Flights in the air";
            // 
            // flightsGrid
            // 
            this.flightsGrid.AllowUserToAddRows = false;
            this.flightsGrid.AllowUserToDeleteRows = false;
            this.flightsGrid.AllowUserToResizeRows = false;
            this.flightsGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.flightsGrid.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(28)))), ((int)(((byte)(44)))));
            this.flightsGrid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.flightsGrid.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.flightsGrid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(12)))), ((int)(((byte)(22)))));
            headerStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            headerStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(220)))), ((int)(((byte)(255)))));
            headerStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(12)))), ((int)(((byte)(22)))));
            headerStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(220)))), ((int)(((byte)(255)))));
            this.flightsGrid.ColumnHeadersDefaultCellStyle = headerStyle;
            this.flightsGrid.ColumnHeadersHeight = 32;
            this.flightsGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            cellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(28)))), ((int)(((byte)(44)))));
            cellStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            cellStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(230)))), ((int)(((byte)(245)))));
            cellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(55)))), ((int)(((byte)(85)))));
            cellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.flightsGrid.DefaultCellStyle = cellStyle;
            this.flightsGrid.EnableHeadersVisualStyles = false;
            this.flightsGrid.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(55)))), ((int)(((byte)(80)))));
            this.flightsGrid.Location = new System.Drawing.Point(10, 28);
            this.flightsGrid.MultiSelect = false;
            this.flightsGrid.Name = "flightsGrid";
            this.flightsGrid.ReadOnly = true;
            this.flightsGrid.RowHeadersVisible = false;
            this.flightsGrid.RowTemplate.Height = 28;
            this.flightsGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.flightsGrid.Size = new System.Drawing.Size(280, 440);
            this.flightsGrid.TabIndex = 0;
            this.flightsGrid.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.flightsGrid_CellClick);
            // 
            // groupGame
            // 
            this.groupGame.Controls.Add(this.btnPause);
            this.groupGame.Controls.Add(this.btnStart);
            this.groupGame.Controls.Add(this.btnLoad);
            this.groupGame.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.groupGame.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(170)))), ((int)(((byte)(220)))));
            this.groupGame.Location = new System.Drawing.Point(640, 200);
            this.groupGame.Name = "groupGame";
            this.groupGame.Size = new System.Drawing.Size(220, 180);
            this.groupGame.TabIndex = 1;
            this.groupGame.TabStop = false;
            this.groupGame.Text = "Game";
            // 
            // btnLoad
            // 
            this.btnLoad.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(140)))), ((int)(((byte)(200)))));
            this.btnLoad.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLoad.FlatAppearance.BorderSize = 0;
            this.btnLoad.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(170)))), ((int)(((byte)(230)))));
            this.btnLoad.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoad.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnLoad.ForeColor = System.Drawing.Color.White;
            this.btnLoad.Location = new System.Drawing.Point(15, 32);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(190, 38);
            this.btnLoad.TabIndex = 0;
            this.btnLoad.Text = "Load scenario";
            this.btnLoad.UseVisualStyleBackColor = false;
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);
            // 
            // btnStart
            // 
            this.btnStart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(38)))), ((int)(((byte)(58)))));
            this.btnStart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStart.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(75)))), ((int)(((byte)(110)))));
            this.btnStart.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(55)))), ((int)(((byte)(85)))));
            this.btnStart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStart.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnStart.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(230)))), ((int)(((byte)(245)))));
            this.btnStart.Location = new System.Drawing.Point(15, 78);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(190, 38);
            this.btnStart.TabIndex = 1;
            this.btnStart.Text = "Start";
            this.btnStart.UseVisualStyleBackColor = false;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // btnPause
            // 
            this.btnPause.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(38)))), ((int)(((byte)(58)))));
            this.btnPause.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPause.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(75)))), ((int)(((byte)(110)))));
            this.btnPause.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(55)))), ((int)(((byte)(85)))));
            this.btnPause.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPause.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnPause.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(230)))), ((int)(((byte)(245)))));
            this.btnPause.Location = new System.Drawing.Point(15, 124);
            this.btnPause.Name = "btnPause";
            this.btnPause.Size = new System.Drawing.Size(190, 38);
            this.btnPause.TabIndex = 2;
            this.btnPause.Text = "Pause";
            this.btnPause.UseVisualStyleBackColor = false;
            this.btnPause.Click += new System.EventHandler(this.btnPause_Click);
            // 
            // groupScore
            // 
            this.groupScore.Controls.Add(this.labelOrders);
            this.groupScore.Controls.Add(this.labelWaiting);
            this.groupScore.Controls.Add(this.labelCycles);
            this.groupScore.Controls.Add(this.labelAlarms);
            this.groupScore.Controls.Add(this.labelScore);
            this.groupScore.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.groupScore.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(170)))), ((int)(((byte)(220)))));
            this.groupScore.Location = new System.Drawing.Point(640, 392);
            this.groupScore.Name = "groupScore";
            this.groupScore.Size = new System.Drawing.Size(220, 205);
            this.groupScore.TabIndex = 2;
            this.groupScore.TabStop = false;
            this.groupScore.Text = "Score";
            // 
            // labelScore
            // 
            this.labelScore.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.labelScore.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(220)))), ((int)(((byte)(255)))));
            this.labelScore.Location = new System.Drawing.Point(15, 30);
            this.labelScore.Name = "labelScore";
            this.labelScore.Size = new System.Drawing.Size(190, 36);
            this.labelScore.TabIndex = 0;
            this.labelScore.Text = "Score: 0";
            // 
            // labelAlarms
            // 
            this.labelAlarms.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.labelAlarms.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(230)))), ((int)(((byte)(245)))));
            this.labelAlarms.Location = new System.Drawing.Point(15, 72);
            this.labelAlarms.Name = "labelAlarms";
            this.labelAlarms.Size = new System.Drawing.Size(190, 26);
            this.labelAlarms.TabIndex = 1;
            this.labelAlarms.Text = "Alarms: 0 / 3";
            // 
            // labelCycles
            // 
            this.labelCycles.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.labelCycles.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(230)))), ((int)(((byte)(245)))));
            this.labelCycles.Location = new System.Drawing.Point(15, 100);
            this.labelCycles.Name = "labelCycles";
            this.labelCycles.Size = new System.Drawing.Size(190, 26);
            this.labelCycles.TabIndex = 2;
            this.labelCycles.Text = "Cycles left: -";
            // 
            // labelWaiting
            // 
            this.labelWaiting.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.labelWaiting.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(230)))), ((int)(((byte)(245)))));
            this.labelWaiting.Location = new System.Drawing.Point(15, 128);
            this.labelWaiting.Name = "labelWaiting";
            this.labelWaiting.Size = new System.Drawing.Size(190, 26);
            this.labelWaiting.TabIndex = 3;
            this.labelWaiting.Text = "Flights waiting: -";
            // 
            // labelHelp
            // 
            this.labelHelp.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.labelHelp.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(150)))), ((int)(((byte)(180)))));
            this.labelHelp.Location = new System.Drawing.Point(880, 572);
            this.labelHelp.Name = "labelHelp";
            this.labelHelp.Size = new System.Drawing.Size(300, 110);
            this.labelHelp.TabIndex = 3;
            this.labelHelp.Text = "Click a plane or a row of the table to give orders.\nYellow: a problem is coming. Red: alarm.\nArrives: +10 (+5 if it had no orders)\nOrder: -2     Alarm: -20";
            // 
            // labelStatus
            // 
            this.labelStatus.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.labelStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
            this.labelStatus.Location = new System.Drawing.Point(640, 605);
            this.labelStatus.Name = "labelStatus";
            this.labelStatus.Size = new System.Drawing.Size(220, 28);
            this.labelStatus.TabIndex = 4;
            this.labelStatus.Text = "";
            this.labelStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(38)))), ((int)(((byte)(58)))));
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(75)))), ((int)(((byte)(110)))));
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(55)))), ((int)(((byte)(85)))));
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(230)))), ((int)(((byte)(245)))));
            this.btnClose.Location = new System.Drawing.Point(640, 642);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(220, 38);
            this.btnClose.TabIndex = 5;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // labelTitle
            // 
            this.labelTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.labelTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(220)))), ((int)(((byte)(255)))));
            this.labelTitle.Location = new System.Drawing.Point(0, 12);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(1200, 36);
            this.labelTitle.TabIndex = 0;
            this.labelTitle.Text = "TRAINING MODE  \u2022  ATC RADAR";
            this.labelTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(12)))), ((int)(((byte)(22)))));
            this.panelHeader.Controls.Add(this.labelTitle);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1200, 60);
            this.panelHeader.TabIndex = 20;
            // 
            // timer1
            // 
            this.timer1.Interval = 100;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // timerExplosion
            // 
            this.timerExplosion.Interval = 50;
            this.timerExplosion.Tick += new System.EventHandler(this.timerExplosion_Tick);
            // 
            // TrainingForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(20)))), ((int)(((byte)(32)))));
            this.ClientSize = new System.Drawing.Size(1200, 700);
            this.DoubleBuffered = true;
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.labelStatus);
            this.Controls.Add(this.labelHelp);
            this.Controls.Add(this.groupScore);
            this.Controls.Add(this.groupGame);
            this.Controls.Add(this.groupDifficulty);
            this.Controls.Add(this.groupFlights);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "TrainingForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AirTrafficSim - Training mode";
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.TrainingForm_Paint);
            this.MouseClick += new System.Windows.Forms.MouseEventHandler(this.TrainingForm_MouseClick);
            this.groupDifficulty.ResumeLayout(false);
            this.groupDifficulty.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.flightsGrid)).EndInit();
            this.groupFlights.ResumeLayout(false);
            this.groupGame.ResumeLayout(false);
            this.groupScore.ResumeLayout(false);
            this.panelHeader.ResumeLayout(false);
            this.Deactivate += new System.EventHandler(this.TrainingForm_Deactivate);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupGame;
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnPause;
        private System.Windows.Forms.GroupBox groupScore;
        private System.Windows.Forms.Label labelScore;
        private System.Windows.Forms.Label labelAlarms;
        private System.Windows.Forms.Label labelCycles;
        private System.Windows.Forms.Label labelWaiting;
        private System.Windows.Forms.Label labelHelp;
        private System.Windows.Forms.Label labelStatus;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Timer timerExplosion;
        private System.Windows.Forms.GroupBox groupDifficulty;
        private System.Windows.Forms.RadioButton rbEasy;
        private System.Windows.Forms.RadioButton rbNormal;
        private System.Windows.Forms.RadioButton rbHard;
        private System.Windows.Forms.GroupBox groupFlights;
        private System.Windows.Forms.DataGridView flightsGrid;
        private System.Windows.Forms.Label labelOrders;
    }
}
