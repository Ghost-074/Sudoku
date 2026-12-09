namespace Sudoku
{
    partial class LeaderboardForm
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
            label1 = new Label();
            lblTournamentInfo = new Label();
            label2 = new Label();
            lblMyTotalScore = new Label();
            dgvLeaderboard = new DataGridView();
            colPlace = new DataGridViewTextBoxColumn();
            colName = new DataGridViewTextBoxColumn();
            colScore = new DataGridViewTextBoxColumn();
            btnBack = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvLeaderboard).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(92, 62);
            label1.Name = "label1";
            label1.Size = new Size(48, 15);
            label1.TabIndex = 0;
            label1.Text = "Турнир";
            // 
            // lblTournamentInfo
            // 
            lblTournamentInfo.AutoSize = true;
            lblTournamentInfo.Location = new Point(100, 99);
            lblTournamentInfo.Name = "lblTournamentInfo";
            lblTournamentInfo.Size = new Size(38, 15);
            lblTournamentInfo.TabIndex = 1;
            lblTournamentInfo.Text = "label2";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(483, 66);
            label2.Name = "label2";
            label2.Size = new Size(102, 15);
            label2.TabIndex = 2;
            label2.Text = "Суммарный счет";
            // 
            // lblMyTotalScore
            // 
            lblMyTotalScore.AutoSize = true;
            lblMyTotalScore.Location = new Point(523, 106);
            lblMyTotalScore.Name = "lblMyTotalScore";
            lblMyTotalScore.Size = new Size(38, 15);
            lblMyTotalScore.TabIndex = 3;
            lblMyTotalScore.Text = "label3";
            // 
            // dgvLeaderboard
            // 
            dgvLeaderboard.AllowUserToAddRows = false;
            dgvLeaderboard.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLeaderboard.Columns.AddRange(new DataGridViewColumn[] { colPlace, colName, colScore });
            dgvLeaderboard.Location = new Point(406, 145);
            dgvLeaderboard.Name = "dgvLeaderboard";
            dgvLeaderboard.ReadOnly = true;
            dgvLeaderboard.RowHeadersVisible = false;
            dgvLeaderboard.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLeaderboard.Size = new Size(304, 246);
            dgvLeaderboard.TabIndex = 4;
            // 
            // colPlace
            // 
            colPlace.HeaderText = "Место";
            colPlace.Name = "colPlace";
            colPlace.ReadOnly = true;
            // 
            // colName
            // 
            colName.HeaderText = "Никнейм";
            colName.Name = "colName";
            colName.ReadOnly = true;
            // 
            // colScore
            // 
            colScore.HeaderText = "Счет";
            colScore.Name = "colScore";
            colScore.ReadOnly = true;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(64, 13);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(75, 23);
            btnBack.TabIndex = 5;
            btnBack.Text = "Назад";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // LeaderboardForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnBack);
            Controls.Add(dgvLeaderboard);
            Controls.Add(lblMyTotalScore);
            Controls.Add(label2);
            Controls.Add(lblTournamentInfo);
            Controls.Add(label1);
            Name = "LeaderboardForm";
            Text = "Турнир";
            ((System.ComponentModel.ISupportInitialize)dgvLeaderboard).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label lblTournamentInfo;
        private Label label2;
        private Label lblMyTotalScore;
        private DataGridView dgvLeaderboard;
        private DataGridViewTextBoxColumn colPlace;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colScore;
        private Button btnBack;
    }
}