namespace Sudoku
{
    partial class DailyChallengeForm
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
            calendarDaily = new MonthCalendar();
            lblStatus = new Label();
            btnPlayDaily = new Button();
            SuspendLayout();
            // 
            // calendarDaily
            // 
            calendarDaily.Location = new Point(265, 62);
            calendarDaily.Name = "calendarDaily";
            calendarDaily.TabIndex = 0;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(320, 38);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(38, 15);
            lblStatus.TabIndex = 1;
            lblStatus.Text = "label1";
            // 
            // btnPlayDaily
            // 
            btnPlayDaily.Location = new Point(308, 245);
            btnPlayDaily.Name = "btnPlayDaily";
            btnPlayDaily.Size = new Size(75, 23);
            btnPlayDaily.TabIndex = 2;
            btnPlayDaily.Text = "button1";
            btnPlayDaily.UseVisualStyleBackColor = true;
            btnPlayDaily.Click += btnPlayDaily_Click_1;
            // 
            // DailyChallengeForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(595, 546);
            Controls.Add(btnPlayDaily);
            Controls.Add(lblStatus);
            Controls.Add(calendarDaily);
            Name = "DailyChallengeForm";
            Text = "DailyChallengeForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MonthCalendar calendarDaily;
        private Label lblStatus;
        private Button btnPlayDaily;
    }
}