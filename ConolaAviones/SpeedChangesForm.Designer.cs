namespace AirTrafficSimForms
{
    partial class SpeedChangesForm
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
            this.changesGrid = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.changesGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // changesGrid
            // 
            this.changesGrid.AllowUserToAddRows = false;
            this.changesGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.changesGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.changesGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.changesGrid.Location = new System.Drawing.Point(0, 0);
            this.changesGrid.Name = "changesGrid";
            this.changesGrid.ReadOnly = true;
            this.changesGrid.RowHeadersVisible = false;
            this.changesGrid.RowHeadersWidth = 51;
            this.changesGrid.RowTemplate.Height = 24;
            this.changesGrid.Size = new System.Drawing.Size(800, 450);
            this.changesGrid.TabIndex = 0;
            // 
            // SpeedChangesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.changesGrid);
            this.Name = "SpeedChangesForm";
            this.Text = "SpeedChangesForm";
            ((System.ComponentModel.ISupportInitialize)(this.changesGrid)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView changesGrid;
    }
}