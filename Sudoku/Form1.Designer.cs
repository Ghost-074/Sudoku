namespace Sudoku
{
    partial class Sudoku
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Sudoku));
            label1 = new Label();
            btnEasy = new Button();
            btnAverage = new Button();
            btnDifficult = new Button();
            btnExpert = new Button();
            btnWorkshop = new Button();
            btnEpic = new Button();
            dataGridView1 = new DataGridView();
            btn1 = new Button();
            btn2 = new Button();
            btn3 = new Button();
            btn4 = new Button();
            btn5 = new Button();
            btn6 = new Button();
            btn7 = new Button();
            btn8 = new Button();
            btn9 = new Button();
            btnBack = new Button();
            btnErase = new Button();
            btnPencil = new Button();
            btnClue = new Button();
            panel1 = new Panel();
            btnTournament = new Label();
            lblUserStatus = new Label();
            btnDailyChallenge = new Label();
            lblClassica = new Label();
            label2 = new Label();
            point = new Label();
            btnPause = new Button();
            lblTimer = new Label();
            btnNewGame = new Button();
            btnSaveGame = new Button();
            pnlOverlay = new Panel();
            pnlVictoryCard = new Panel();
            lblWinTime = new Label();
            lblWinErrors = new Label();
            btnPlayAgain = new Button();
            label7 = new Label();
            tableLayoutPanel2 = new TableLayoutPanel();
            lblStatSeries = new Label();
            label14 = new Label();
            lblStatScore = new Label();
            label12 = new Label();
            lblStatTime = new Label();
            label10 = new Label();
            lblStatLevel = new Label();
            label8 = new Label();
            tableLayoutPanel1 = new TableLayoutPanel();
            lblTournScore = new Label();
            label6 = new Label();
            lblTournPlace = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            lblModeDescription = new Label();
            lblNum_of_errors = new Label();
            btnLoadSavedGame = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel1.SuspendLayout();
            pnlOverlay.SuspendLayout();
            pnlVictoryCard.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(14, 152);
            label1.Name = "label1";
            label1.Size = new Size(48, 15);
            label1.TabIndex = 0;
            label1.Text = "Уровни";
            // 
            // btnEasy
            // 
            btnEasy.Location = new Point(73, 147);
            btnEasy.Name = "btnEasy";
            btnEasy.Size = new Size(75, 25);
            btnEasy.TabIndex = 1;
            btnEasy.Text = "Легкий";
            btnEasy.UseVisualStyleBackColor = true;
            // 
            // btnAverage
            // 
            btnAverage.Location = new Point(148, 147);
            btnAverage.Name = "btnAverage";
            btnAverage.Size = new Size(75, 25);
            btnAverage.TabIndex = 2;
            btnAverage.Text = "Средний";
            btnAverage.UseVisualStyleBackColor = true;
            // 
            // btnDifficult
            // 
            btnDifficult.Location = new Point(223, 147);
            btnDifficult.Name = "btnDifficult";
            btnDifficult.Size = new Size(75, 25);
            btnDifficult.TabIndex = 3;
            btnDifficult.Text = "Сложный";
            btnDifficult.UseVisualStyleBackColor = true;
            // 
            // btnExpert
            // 
            btnExpert.Location = new Point(298, 147);
            btnExpert.Name = "btnExpert";
            btnExpert.Size = new Size(75, 25);
            btnExpert.TabIndex = 4;
            btnExpert.Text = "Эксперт";
            btnExpert.UseVisualStyleBackColor = true;
            // 
            // btnWorkshop
            // 
            btnWorkshop.Location = new Point(373, 147);
            btnWorkshop.Name = "btnWorkshop";
            btnWorkshop.Size = new Size(75, 25);
            btnWorkshop.TabIndex = 5;
            btnWorkshop.Text = "Мастер";
            btnWorkshop.UseVisualStyleBackColor = true;
            // 
            // btnEpic
            // 
            btnEpic.Location = new Point(448, 147);
            btnEpic.Name = "btnEpic";
            btnEpic.Size = new Size(75, 25);
            btnEpic.TabIndex = 6;
            btnEpic.Text = "Эпическая";
            btnEpic.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AllowUserToOrderColumns = true;
            dataGridView1.AllowUserToResizeColumns = false;
            dataGridView1.AllowUserToResizeRows = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.ColumnHeadersVisible = false;
            dataGridView1.Location = new Point(73, 192);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dataGridView1.Size = new Size(450, 450);
            dataGridView1.TabIndex = 7;
            dataGridView1.CellPainting += dataGridView1_CellPainting;
            // 
            // btn1
            // 
            btn1.Font = new Font("Segoe UI", 36F, FontStyle.Regular, GraphicsUnit.Point, 204);
            btn1.Location = new Point(554, 279);
            btn1.Name = "btn1";
            btn1.Size = new Size(75, 75);
            btn1.TabIndex = 8;
            btn1.Text = "1";
            btn1.UseVisualStyleBackColor = true;
            // 
            // btn2
            // 
            btn2.Font = new Font("Segoe UI", 36F, FontStyle.Regular, GraphicsUnit.Point, 204);
            btn2.Location = new Point(635, 279);
            btn2.Name = "btn2";
            btn2.Size = new Size(75, 75);
            btn2.TabIndex = 9;
            btn2.Text = "2";
            btn2.UseVisualStyleBackColor = true;
            // 
            // btn3
            // 
            btn3.Font = new Font("Segoe UI", 36F);
            btn3.Location = new Point(716, 279);
            btn3.Name = "btn3";
            btn3.Size = new Size(75, 75);
            btn3.TabIndex = 10;
            btn3.Text = "3";
            btn3.UseVisualStyleBackColor = true;
            // 
            // btn4
            // 
            btn4.Font = new Font("Segoe UI", 36F);
            btn4.Location = new Point(554, 360);
            btn4.Name = "btn4";
            btn4.Size = new Size(75, 75);
            btn4.TabIndex = 11;
            btn4.Text = "4";
            btn4.UseVisualStyleBackColor = true;
            // 
            // btn5
            // 
            btn5.Font = new Font("Segoe UI", 36F);
            btn5.Location = new Point(635, 360);
            btn5.Name = "btn5";
            btn5.Size = new Size(75, 75);
            btn5.TabIndex = 12;
            btn5.Text = "5";
            btn5.UseVisualStyleBackColor = true;
            // 
            // btn6
            // 
            btn6.Font = new Font("Segoe UI", 36F);
            btn6.Location = new Point(716, 360);
            btn6.Name = "btn6";
            btn6.Size = new Size(75, 75);
            btn6.TabIndex = 13;
            btn6.Text = "6";
            btn6.UseVisualStyleBackColor = true;
            // 
            // btn7
            // 
            btn7.Font = new Font("Segoe UI", 36F);
            btn7.Location = new Point(554, 441);
            btn7.Name = "btn7";
            btn7.Size = new Size(75, 75);
            btn7.TabIndex = 14;
            btn7.Text = "7";
            btn7.UseVisualStyleBackColor = true;
            // 
            // btn8
            // 
            btn8.Font = new Font("Segoe UI", 36F);
            btn8.Location = new Point(635, 441);
            btn8.Name = "btn8";
            btn8.Size = new Size(75, 75);
            btn8.TabIndex = 15;
            btn8.Text = "8";
            btn8.UseVisualStyleBackColor = true;
            // 
            // btn9
            // 
            btn9.Font = new Font("Segoe UI", 36F);
            btn9.Location = new Point(716, 441);
            btn9.Name = "btn9";
            btn9.Size = new Size(75, 75);
            btn9.TabIndex = 16;
            btn9.Text = "9";
            btn9.UseVisualStyleBackColor = true;
            // 
            // btnBack
            // 
            btnBack.Image = (Image)resources.GetObject("btnBack.Image");
            btnBack.Location = new Point(554, 215);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(50, 50);
            btnBack.TabIndex = 17;
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += BtnBack_Click;
            // 
            // btnErase
            // 
            btnErase.Location = new Point(740, 215);
            btnErase.Name = "btnErase";
            btnErase.Size = new Size(50, 50);
            btnErase.TabIndex = 18;
            btnErase.Text = "Стереть";
            btnErase.UseVisualStyleBackColor = true;
            btnErase.Click += BtnErase_Click;
            // 
            // btnPencil
            // 
            btnPencil.Location = new Point(678, 215);
            btnPencil.Name = "btnPencil";
            btnPencil.Size = new Size(50, 50);
            btnPencil.TabIndex = 19;
            btnPencil.Text = "Карандаш";
            btnPencil.UseVisualStyleBackColor = true;
            btnPencil.Click += BtnPencil_Click;
            // 
            // btnClue
            // 
            btnClue.Location = new Point(616, 215);
            btnClue.Name = "btnClue";
            btnClue.Size = new Size(50, 50);
            btnClue.TabIndex = 20;
            btnClue.Text = "Подсказка";
            btnClue.UseVisualStyleBackColor = true;
            btnClue.Click += BtnClue_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(btnTournament);
            panel1.Controls.Add(lblUserStatus);
            panel1.Controls.Add(btnDailyChallenge);
            panel1.Controls.Add(lblClassica);
            panel1.Controls.Add(label2);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(822, 85);
            panel1.TabIndex = 21;
            // 
            // btnTournament
            // 
            btnTournament.AutoSize = true;
            btnTournament.Location = new Point(414, 38);
            btnTournament.Name = "btnTournament";
            btnTournament.Size = new Size(48, 15);
            btnTournament.TabIndex = 6;
            btnTournament.Text = "Турнир";
            btnTournament.Click += btnTournament_Click;
            // 
            // lblUserStatus
            // 
            lblUserStatus.AutoSize = true;
            lblUserStatus.Location = new Point(672, 38);
            lblUserStatus.Name = "lblUserStatus";
            lblUserStatus.Size = new Size(38, 15);
            lblUserStatus.TabIndex = 5;
            lblUserStatus.Text = "label3";
            // 
            // btnDailyChallenge
            // 
            btnDailyChallenge.AutoSize = true;
            btnDailyChallenge.Location = new Point(467, 38);
            btnDailyChallenge.Name = "btnDailyChallenge";
            btnDailyChallenge.Size = new Size(136, 15);
            btnDailyChallenge.TabIndex = 3;
            btnDailyChallenge.Text = "Ежедневное испытание";
            btnDailyChallenge.Click += btnDailyChallenge_Click_1;
            // 
            // lblClassica
            // 
            lblClassica.AutoSize = true;
            lblClassica.Location = new Point(223, 38);
            lblClassica.Name = "lblClassica";
            lblClassica.Size = new Size(58, 15);
            lblClassica.TabIndex = 2;
            lblClassica.Text = "Классика";
            // 
            // label2
            // 
            label2.Font = new Font("Microsoft Sans Serif", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(62, 19);
            label2.Name = "label2";
            label2.Size = new Size(131, 54);
            label2.TabIndex = 1;
            label2.Text = "Sudoku";
            // 
            // point
            // 
            point.Location = new Point(653, 208);
            point.Name = "point";
            point.Size = new Size(20, 20);
            point.TabIndex = 22;
            point.Text = "3";
            point.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnPause
            // 
            btnPause.AutoSize = true;
            btnPause.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnPause.Image = (Image)resources.GetObject("btnPause.Image");
            btnPause.Location = new Point(740, 173);
            btnPause.Name = "btnPause";
            btnPause.Size = new Size(36, 36);
            btnPause.TabIndex = 24;
            btnPause.UseVisualStyleBackColor = true;
            btnPause.Click += btnPause_Click;
            // 
            // lblTimer
            // 
            lblTimer.Location = new Point(727, 147);
            lblTimer.Name = "lblTimer";
            lblTimer.Size = new Size(63, 15);
            lblTimer.TabIndex = 25;
            lblTimer.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnNewGame
            // 
            btnNewGame.Location = new Point(554, 529);
            btnNewGame.Name = "btnNewGame";
            btnNewGame.Size = new Size(237, 40);
            btnNewGame.TabIndex = 27;
            btnNewGame.Text = "Новая игра";
            btnNewGame.UseVisualStyleBackColor = true;
            btnNewGame.Click += btnNewGame_Click;
            // 
            // btnSaveGame
            // 
            btnSaveGame.Location = new Point(554, 583);
            btnSaveGame.Name = "btnSaveGame";
            btnSaveGame.Size = new Size(237, 40);
            btnSaveGame.TabIndex = 28;
            btnSaveGame.Text = "Сохранить";
            btnSaveGame.UseVisualStyleBackColor = true;
            btnSaveGame.Click += btnSaveGame_Click_1;
            // 
            // pnlOverlay
            // 
            pnlOverlay.BackColor = Color.FromArgb(192, 190, 190);
            pnlOverlay.Controls.Add(pnlVictoryCard);
            pnlOverlay.Location = new Point(797, 99);
            pnlOverlay.Name = "pnlOverlay";
            pnlOverlay.Size = new Size(822, 663);
            pnlOverlay.TabIndex = 29;
            pnlOverlay.Visible = false;
            // 
            // pnlVictoryCard
            // 
            pnlVictoryCard.BackColor = Color.White;
            pnlVictoryCard.Controls.Add(lblWinTime);
            pnlVictoryCard.Controls.Add(lblWinErrors);
            pnlVictoryCard.Controls.Add(btnPlayAgain);
            pnlVictoryCard.Controls.Add(label7);
            pnlVictoryCard.Controls.Add(tableLayoutPanel2);
            pnlVictoryCard.Controls.Add(tableLayoutPanel1);
            pnlVictoryCard.Controls.Add(label4);
            pnlVictoryCard.Controls.Add(label3);
            pnlVictoryCard.Location = new Point(78, 71);
            pnlVictoryCard.Name = "pnlVictoryCard";
            pnlVictoryCard.Size = new Size(666, 521);
            pnlVictoryCard.TabIndex = 0;
            // 
            // lblWinTime
            // 
            lblWinTime.AutoSize = true;
            lblWinTime.Location = new Point(367, 77);
            lblWinTime.Name = "lblWinTime";
            lblWinTime.Size = new Size(0, 15);
            lblWinTime.TabIndex = 9;
            // 
            // lblWinErrors
            // 
            lblWinErrors.AutoSize = true;
            lblWinErrors.Location = new Point(575, 72);
            lblWinErrors.Name = "lblWinErrors";
            lblWinErrors.Size = new Size(0, 15);
            lblWinErrors.TabIndex = 8;
            // 
            // btnPlayAgain
            // 
            btnPlayAgain.Location = new Point(431, 430);
            btnPlayAgain.Name = "btnPlayAgain";
            btnPlayAgain.Size = new Size(134, 23);
            btnPlayAgain.TabIndex = 7;
            btnPlayAgain.Text = "Новая игра";
            btnPlayAgain.UseVisualStyleBackColor = true;
            btnPlayAgain.Click += btnPlayAgain_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(389, 264);
            label7.Name = "label7";
            label7.Size = new Size(68, 15);
            label7.TabIndex = 6;
            label7.Text = "Статистика";
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 2;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 71.5F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28.5F));
            tableLayoutPanel2.Controls.Add(lblStatSeries, 1, 3);
            tableLayoutPanel2.Controls.Add(label14, 0, 3);
            tableLayoutPanel2.Controls.Add(lblStatScore, 1, 2);
            tableLayoutPanel2.Controls.Add(label12, 0, 2);
            tableLayoutPanel2.Controls.Add(lblStatTime, 1, 1);
            tableLayoutPanel2.Controls.Add(label10, 0, 1);
            tableLayoutPanel2.Controls.Add(lblStatLevel, 1, 0);
            tableLayoutPanel2.Controls.Add(label8, 0, 0);
            tableLayoutPanel2.Location = new Point(370, 294);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 4;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel2.Size = new Size(252, 111);
            tableLayoutPanel2.TabIndex = 5;
            // 
            // lblStatSeries
            // 
            lblStatSeries.AutoSize = true;
            lblStatSeries.Location = new Point(183, 90);
            lblStatSeries.Name = "lblStatSeries";
            lblStatSeries.Size = new Size(44, 15);
            lblStatSeries.TabIndex = 7;
            lblStatSeries.Text = "label15";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(3, 90);
            label14.Name = "label14";
            label14.Size = new Size(165, 15);
            label14.TabIndex = 6;
            label14.Text = "Серия правильных решений";
            // 
            // lblStatScore
            // 
            lblStatScore.AutoSize = true;
            lblStatScore.Location = new Point(183, 70);
            lblStatScore.Name = "lblStatScore";
            lblStatScore.Size = new Size(44, 15);
            lblStatScore.TabIndex = 5;
            lblStatScore.Text = "label13";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(3, 70);
            label12.Name = "label12";
            label12.Size = new Size(36, 15);
            label12.TabIndex = 4;
            label12.Text = "Счет ";
            // 
            // lblStatTime
            // 
            lblStatTime.AutoSize = true;
            lblStatTime.Location = new Point(183, 35);
            lblStatTime.Name = "lblStatTime";
            lblStatTime.Size = new Size(44, 15);
            lblStatTime.TabIndex = 3;
            lblStatTime.Text = "label11";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(3, 35);
            label10.Name = "label10";
            label10.Size = new Size(45, 15);
            label10.TabIndex = 2;
            label10.Text = "Время ";
            // 
            // lblStatLevel
            // 
            lblStatLevel.AutoSize = true;
            lblStatLevel.Location = new Point(183, 0);
            lblStatLevel.Name = "lblStatLevel";
            lblStatLevel.Size = new Size(38, 15);
            lblStatLevel.TabIndex = 1;
            lblStatLevel.Text = "label9";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(3, 0);
            label8.Name = "label8";
            label8.Size = new Size(56, 15);
            label8.TabIndex = 0;
            label8.Text = "Уровень ";
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 71.0317459F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28.9682541F));
            tableLayoutPanel1.Controls.Add(lblTournScore, 1, 1);
            tableLayoutPanel1.Controls.Add(label6, 0, 1);
            tableLayoutPanel1.Controls.Add(lblTournPlace, 1, 0);
            tableLayoutPanel1.Controls.Add(label5, 0, 0);
            tableLayoutPanel1.Location = new Point(370, 132);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(252, 100);
            tableLayoutPanel1.TabIndex = 4;
            // 
            // lblTournScore
            // 
            lblTournScore.AutoSize = true;
            lblTournScore.Location = new Point(182, 50);
            lblTournScore.Name = "lblTournScore";
            lblTournScore.Size = new Size(42, 15);
            lblTournScore.TabIndex = 5;
            lblTournScore.Text = "Место";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(3, 50);
            label6.Name = "label6";
            label6.Size = new Size(102, 15);
            label6.TabIndex = 4;
            label6.Text = "Суммарный счет";
            // 
            // lblTournPlace
            // 
            lblTournPlace.AutoSize = true;
            lblTournPlace.Location = new Point(182, 0);
            lblTournPlace.Name = "lblTournPlace";
            lblTournPlace.Size = new Size(13, 15);
            lblTournPlace.TabIndex = 3;
            lblTournPlace.Text = "1";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(3, 0);
            label5.Name = "label5";
            label5.Size = new Size(42, 15);
            label5.TabIndex = 2;
            label5.Text = "Место";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(398, 104);
            label4.Name = "label4";
            label4.Size = new Size(48, 15);
            label4.TabIndex = 1;
            label4.Text = "Турнир";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(407, 52);
            label3.Name = "label3";
            label3.Size = new Size(162, 15);
            label3.TabIndex = 0;
            label3.Text = "Полученные очки за судоку";
            // 
            // lblModeDescription
            // 
            lblModeDescription.AutoSize = true;
            lblModeDescription.Location = new Point(347, 99);
            lblModeDescription.Name = "lblModeDescription";
            lblModeDescription.Size = new Size(0, 15);
            lblModeDescription.TabIndex = 30;
            // 
            // lblNum_of_errors
            // 
            lblNum_of_errors.Location = new Point(554, 157);
            lblNum_of_errors.Name = "lblNum_of_errors";
            lblNum_of_errors.Size = new Size(63, 15);
            lblNum_of_errors.TabIndex = 31;
            lblNum_of_errors.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnLoadSavedGame
            // 
            btnLoadSavedGame.Location = new Point(554, 629);
            btnLoadSavedGame.Name = "btnLoadSavedGame";
            btnLoadSavedGame.Size = new Size(237, 40);
            btnLoadSavedGame.TabIndex = 32;
            btnLoadSavedGame.Text = "Сохранить";
            btnLoadSavedGame.UseVisualStyleBackColor = true;
            btnLoadSavedGame.Click += btnLoadSavedGame_Click;
            // 
            // Sudoku
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(822, 748);
            Controls.Add(btnLoadSavedGame);
            Controls.Add(lblNum_of_errors);
            Controls.Add(lblModeDescription);
            Controls.Add(pnlOverlay);
            Controls.Add(btnSaveGame);
            Controls.Add(btnNewGame);
            Controls.Add(lblTimer);
            Controls.Add(btnPause);
            Controls.Add(point);
            Controls.Add(panel1);
            Controls.Add(btnClue);
            Controls.Add(btnPencil);
            Controls.Add(btnErase);
            Controls.Add(btnBack);
            Controls.Add(btn9);
            Controls.Add(btn8);
            Controls.Add(btn7);
            Controls.Add(btn6);
            Controls.Add(btn5);
            Controls.Add(btn4);
            Controls.Add(btn3);
            Controls.Add(btn2);
            Controls.Add(btn1);
            Controls.Add(dataGridView1);
            Controls.Add(btnEpic);
            Controls.Add(btnWorkshop);
            Controls.Add(btnExpert);
            Controls.Add(btnDifficult);
            Controls.Add(btnAverage);
            Controls.Add(btnEasy);
            Controls.Add(label1);
            Name = "Sudoku";
            Text = "Судоку";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            pnlOverlay.ResumeLayout(false);
            pnlVictoryCard.ResumeLayout(false);
            pnlVictoryCard.PerformLayout();
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnEasy;
        private Button btnAverage;
        private Button btnDifficult;
        private Button btnExpert;
        private Button btnWorkshop;
        private Button btnEpic;
        private DataGridView dataGridView1;
        private Button btn1;
        private Button btn2;
        private Button btn3;
        private Button btn4;
        private Button btn5;
        private Button btn6;
        private Button btn7;
        private Button btn8;
        private Button btn9;
        private Button btnBack;
        private Button btnErase;
        private Button btnPencil;
        private Button btnClue;
        private Panel panel1;
        private Button btnRegistration;
        private Label label2;
        private Label point;
        private Button btnPause;
        private Label lblTimer;
        private Label label5;
        private Label btnDailyChallenge;
        private Label lblClassica;
        private Label lblUserStatus;
        private Button btnNewGame;
        private Button btnSaveGame;
        private Label btnTournament;
        private Panel pnlOverlay;
        private Panel pnlVictoryCard;
        private Label label4;
        private Label label3;
        private TableLayoutPanel tableLayoutPanel1;
        private Label lblTournPlace;
        private Label lblTournScore;
        private Label label6;
        private Label label7;
        private TableLayoutPanel tableLayoutPanel2;
        private Label lblStatSeries;
        private Label label14;
        private Label lblStatScore;
        private Label label12;
        private Label lblStatTime;
        private Label label10;
        private Label lblStatLevel;
        private Label label8;
        private Button btnPlayAgain;
        private Label lblWinTime;
        private Label lblWinErrors;
        private Label lblModeDescription;
        private Label lblNum_of_errors;
        private Button btnLoadSavedGame;
    }
}
