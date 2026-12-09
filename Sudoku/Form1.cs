using Sudoku.Models;

namespace Sudoku
{
    public partial class Sudoku : Form
    {
        private int currentUserId;
        private string currentUserLogin;
        public Sudoku(int userId, string userLogin)
        {
            InitializeComponent();
            SetupTimerAndPause();

            currentUserId = userId;
            currentUserLogin = userLogin;

            ConfigureInterfaceByRole();
            this.Text = $"Судоку - Игрок: {currentUserLogin}";
        }

        private void ConfigureInterfaceByRole()
        {
            if (currentUserId == 0)
            {
                lblUserStatus.Text = "Регистрация / Вход";

                btnSaveGame.Visible = false;

                btnTournament.Visible = false;
                btnDailyChallenge.Visible = false;
            }
            else
            {
                lblUserStatus.Text = currentUserLogin;

                btnSaveGame.Visible = true;

                btnTournament.Visible = true;
                btnDailyChallenge.Visible = true;
            }
        }

        private int[,] solutionBoard = new int[9, 9];
        private int[,] playableBoard = new int[9, 9];
        private bool[,] isInitialCell = new bool[9, 9];

        private int currentDifficultyCells = 30;
        private int errorCount = 0;

        private bool isPencilMode = false;
        private Random rand = new Random();

        private Stack<MoveState> moveHistory = new Stack<MoveState>();

        private System.Windows.Forms.Timer gameTimer = new System.Windows.Forms.Timer();
        private int elapsedSeconds = 0;
        private bool isPaused = false;
        private Panel pnlPauseOverlay;
        private class MoveState
        {
            public int Row, Col;
            public string Value;
            public int BoardValue;
            public Color ForeColor;
            public Font Font;
        }




        private void SetupTimerAndPause()
        {
            gameTimer.Interval = 1000;
            gameTimer.Tick += GameTimer_Tick;

            pnlPauseOverlay = new Panel
            {
                Location = dataGridView1.Location,
                Size = dataGridView1.Size,
                BackColor = Color.WhiteSmoke,
                BorderStyle = BorderStyle.FixedSingle,
                Visible = false,
            };

            Label lblPause = new Label
            {
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Color.DimGray
            };

            pnlPauseOverlay.Controls.Add(lblPause);
            this.Controls.Add(pnlPauseOverlay);
            pnlPauseOverlay.BringToFront();

            btnPause.Click += btnPause_Click;

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            SetupSudokuGrid();
            BindEvents();
            GenerateNewGame(1);
        }
        private void GameTimer_Tick(object sender, EventArgs e)
        {
            elapsedSeconds++;
            UpdateTimerLabel();
        }

        private void UpdateTimerLabel()
        {
            int minutes = elapsedSeconds / 60;
            int seconds = elapsedSeconds % 60;
            lblTimer.Text = $"{minutes:D2}:{seconds:D2}";
        }

        private void btnPause_Click(object sender, EventArgs e)
        {
            isPaused = !isPaused;

            if (isPaused)
            {
                gameTimer.Stop();
                pnlPauseOverlay.Visible = true;
                pnlPauseOverlay.BringToFront();
            }
            else
            {
                gameTimer.Start();
                pnlPauseOverlay.Visible = false;
            }
        }


        private void BindEvents()
        {
            btnEasy.Click += (s, e) => GenerateNewGame(30);
            btnAverage.Click += (s, e) => GenerateNewGame(40);
            btnDifficult.Click += (s, e) => GenerateNewGame(48);
            btnExpert.Click += (s, e) => GenerateNewGame(54);
            btnWorkshop.Click += (s, e) => GenerateNewGame(58);
            btnEpic.Click += (s, e) => GenerateNewGame(62);

            Button[] numButtons = { btn1, btn2, btn3, btn4, btn5, btn6, btn7, btn8, btn9 };
            for (int i = 0; i < numButtons.Length; i++)
            {
                int number = i + 1;
                numButtons[i].Click += (s, e) => EnterNumber(number);
            }

            btnErase.Click += BtnErase_Click;
            btnPencil.Click += BtnPencil_Click;
            btnClue.Click += BtnClue_Click;
            btnBack.Click += BtnBack_Click;

        }

        private void SetupSudokuGrid()
        {
            dataGridView1.ColumnCount = 9;
            dataGridView1.RowCount = 9;
            dataGridView1.ReadOnly = true;
            dataGridView1.MultiSelect = false;
            dataGridView1.ScrollBars = ScrollBars.None;

            // Скрываем системные заголовки, чтобы сетка была ровно 9x9
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.ColumnHeadersVisible = false;

            // Включаем тонкие серые линии между всеми клетками
            dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            dataGridView1.GridColor = Color.Silver;

            dataGridView1.DefaultCellStyle.SelectionBackColor = Color.LightSkyBlue;
            dataGridView1.DefaultCellStyle.SelectionForeColor = Color.Black;

            int cellSize = dataGridView1.Width / 9;
            for (int i = 0; i < 9; i++)
            {
                dataGridView1.Columns[i].Width = cellSize;
                dataGridView1.Rows[i].Height = cellSize;
                dataGridView1.Columns[i].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dataGridView1.Columns[i].DefaultCellStyle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            }

            // Защита от двойной подписки на событие, если метод вызывается повторно
            dataGridView1.CellPainting -= dataGridView1_CellPainting;
            dataGridView1.CellPainting += dataGridView1_CellPainting;
        }


        private void dataGridView1_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {

            e.Paint(e.CellBounds, DataGridViewPaintParts.All & ~DataGridViewPaintParts.Border);

            using (Pen thinPen = new Pen(Color.LightGray, 1))
            {
                e.Graphics.DrawRectangle(thinPen, e.CellBounds.Left, e.CellBounds.Top, e.CellBounds.Width - 1, e.CellBounds.Height - 1);
            }

            using (Pen thickPen = new Pen(Color.Black, 3))
            {
                if (e.RowIndex % 3 == 0)
                    e.Graphics.DrawLine(thickPen, e.CellBounds.Left, e.CellBounds.Top, e.CellBounds.Right, e.CellBounds.Top);

                if (e.ColumnIndex % 3 == 0)
                    e.Graphics.DrawLine(thickPen, e.CellBounds.Left, e.CellBounds.Top, e.CellBounds.Left, e.CellBounds.Bottom);

                if (e.RowIndex == 8)
                    e.Graphics.DrawLine(thickPen, e.CellBounds.Left, e.CellBounds.Bottom - 1, e.CellBounds.Right, e.CellBounds.Bottom - 1);

                if (e.ColumnIndex == 8)
                    e.Graphics.DrawLine(thickPen, e.CellBounds.Right - 1, e.CellBounds.Top, e.CellBounds.Right - 1, e.CellBounds.Bottom);
            }

            e.Handled = true;
        }


        private void GenerateNewGame(int cellToRemove)
        {
            int[,] baseMatrix =
            {
                {1,2,3, 4,5,6, 7,8,9},
                {4,5,6, 7,8,9, 1,2,3},
                {7,8,9, 1,2,3, 4,5,6},
                {2,3,1, 5,6,4, 8,9,7},
                {5,6,4, 8,9,7, 2,3,1},
                {8,9,7, 2,3,1, 5,6,4},
                {3,1,2, 6,4,5, 9,7,8},
                {6,4,5, 9,7,8, 3,1,2},
                {9,7,8, 3,1,2, 6,4,5}
            };

            if (rand.Next(2) == 0) Transpose(baseMatrix);

            for (int i = 0; i < 50; i++)
            {
                SwapRowsSmall(baseMatrix);
                SwapColsSmall(baseMatrix);
                SwapRowsArea(baseMatrix);
                SwapColsArea(baseMatrix);
            }
            ShuffleDigits(baseMatrix);

            int removed = 0;

            for (int r = 0; r < 9; r++)
            {
                for (int c = 0; c < 9; c++)
                {
                    solutionBoard[r, c] = baseMatrix[r, c];
                    playableBoard[r, c] = baseMatrix[r, c];
                    isInitialCell[r, c] = true;
                }
            }

            while (removed < cellToRemove)
            {
                int r = rand.Next(9);
                int c = rand.Next(9);
                if (playableBoard[r, c] != 0)
                {
                    playableBoard[r, c] = 0;
                    isInitialCell[r, c] = false;
                    removed++;
                }
            }
            RenderBoard();

            elapsedSeconds = 0;
            isPaused = false;
            pnlPauseOverlay.Visible = false;
            UpdateTimerLabel();
            gameTimer.Start();
        }

        private void SwapRowsSmall(int[,] baseMatrix)
        {
            int area = rand.Next(3) * 3;
            int r1 = area + rand.Next(3);
            int r2 = area + rand.Next(3);

            for (int col = 0; col < 9; col++)
            {
                (baseMatrix[r1, col], baseMatrix[r2, col]) = (baseMatrix[r2, col], baseMatrix[r1, col]);
            }
        }

        private void SwapColsSmall(int[,] baseMatrix)
        {
            int area = rand.Next(3) * 3;
            int c1 = area + rand.Next(3);
            int c2 = area + rand.Next(3);

            for (int r = 0; r < 9; r++)
            {
                (baseMatrix[r, c1], baseMatrix[r, c2]) = (baseMatrix[r, c2], baseMatrix[r, c1]);
            }
        }

        private void SwapRowsArea(int[,] baseMatrix)
        {
            int area1 = rand.Next(3) * 3;
            int area2 = rand.Next(3) * 3;

            for (int i = 0; i < 3; i++)
            {
                for (int c = 0; c < 9; c++)
                {
                    (baseMatrix[area1 + i, c], baseMatrix[area2 + i, c]) = (baseMatrix[area2 + i, c], baseMatrix[area1 + i, c]);
                }
            }

        }

        private void SwapColsArea(int[,] baseMatrix)
        {
            int area1 = rand.Next(3) * 3;
            int area2 = rand.Next(3) * 3;
            for (int i = 0; i < 3; i++)
            {
                for (int r = 0; r < 9; r++)
                {
                    (baseMatrix[r, area1 + i], baseMatrix[r, area2 + i]) = (baseMatrix[r, area2 + i], baseMatrix[r, area1 + i]);
                }
            }
        }

        private void Transpose(int[,] baseMatrix)
        {
            for (int r = 0; r < 9; r++)
            {
                for (int c = r + 1; c < 9; c++)
                {
                    (baseMatrix[r, c], baseMatrix[c, r]) = (baseMatrix[c, r], baseMatrix[r, c]);
                }
            }
        }

        private void ShuffleDigits(int[,] matrix)
        {
            int[] digits = { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
            for (int i = digits.Length - 1; i > 0; i--)
            {
                int j = rand.Next(i + 1);
                (digits[i], digits[j]) = (digits[j], digits[i]);
            }

            for (int r = 0; r < 9; r++)
            {
                for (int c = 0; c < 9; c++)
                {
                    matrix[r, c] = digits[matrix[r, c] - 1];
                }
            }
        }

        private void RenderBoard()
        {
            for (int r = 0; r < 9; r++)
            {
                for (int c = 0; c < 9; c++)
                {
                    var cell = dataGridView1.Rows[r].Cells[c];
                    cell.Style.Font = new Font("Segoe UI", 16, FontStyle.Bold);

                    if (playableBoard[r, c] != 0)
                    {
                        cell.Value = playableBoard[r, c];
                        cell.Style.ForeColor = Color.Black;
                        cell.Style.BackColor = Color.WhiteSmoke;
                    }
                    else
                    {
                        cell.Value = "";
                        cell.Style.ForeColor = Color.RoyalBlue;
                        cell.Style.BackColor = Color.White;
                    }
                }
            }
        }
        private void EnterNumber(int number)
        {
            if (dataGridView1.CurrentCell == null) return;
            int r = dataGridView1.CurrentCell.RowIndex;
            int c = dataGridView1.CurrentCell.ColumnIndex;
            if (isInitialCell[r, c]) return;

            var cell = dataGridView1.Rows[r].Cells[c];

            // СОХРАНЯЕМ СОСТОЯНИЕ ПЕРЕД ИЗМЕНЕНИЕМ
            moveHistory.Push(new MoveState
            {
                Row = r,
                Col = c,
                Value = cell.Value?.ToString() ?? "",
                BoardValue = playableBoard[r, c],
                ForeColor = cell.Style.ForeColor,
                Font = cell.Style.Font
            });

            if (isPencilMode)
            {
                playableBoard[r, c] = 0;
                cell.Style.Font = new Font("Segoe UI", 8, FontStyle.Regular);
                cell.Style.ForeColor = Color.DimGray;

                string currentVal = cell.Value?.ToString() ?? "";
                string numStr = number.ToString();

                // Логика добавления/удаления заметки
                if (currentVal.Contains(numStr))
                    currentVal = currentVal.Replace(numStr, "").Trim();
                else
                    currentVal = string.Join(" ", (currentVal.Replace(" ", "") + numStr).OrderBy(ch => ch));

                cell.Value = currentVal;
            }
            else
            {
                cell.Style.Font = new Font("Segoe UI", 16, FontStyle.Bold);
                cell.Value = number.ToString();
                playableBoard[r, c] = number;

                if (number == solutionBoard[r, c])
                {
                    cell.Style.ForeColor = Color.RoyalBlue;
                    CheckWinCondition();
                }
                else
                {
                    cell.Style.ForeColor = Color.Crimson;
                    errorCount++;
                    lblNum_of_errors.Text = $"Ошибки {errorCount} /3";

                    if (errorCount >= 3)
                    {
                        MessageBox.Show("3 ошибки! Игра окончена.", "Поражение", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        dataGridView1.Enabled = false;
                        gameTimer.Stop();
                    }
                }
            }
        }
        private void BtnErase_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentCell == null) return;

            int r = dataGridView1.CurrentCell.RowIndex;
            int c = dataGridView1.CurrentCell.ColumnIndex;

            if (isInitialCell[r, c]) return;

            var cell = dataGridView1.Rows[r].Cells[c];
            cell.Value = "";
            playableBoard[r, c] = 0;
        }
        // Кнопка "Карандаш"
        private void BtnPencil_Click(object sender, EventArgs e)
        {
            isPencilMode = !isPencilMode;
            btnPencil.BackColor = isPencilMode ? Color.LightSkyBlue : SystemColors.Control;
        }
        // Кнопка "Подсказка"
        private void BtnClue_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentCell == null) return;

            int r = dataGridView1.CurrentCell.RowIndex;
            int c = dataGridView1.CurrentCell.ColumnIndex;

            if (isInitialCell[r, c] || playableBoard[r, c] == solutionBoard[r, c]) return;

            var cell = dataGridView1.Rows[r].Cells[c];


            int correctNum = solutionBoard[r, c];
            playableBoard[r, c] = correctNum;
            isInitialCell[r, c] = true;

            cell.Style.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            cell.Style.ForeColor = Color.SeaGreen;
            cell.Value = correctNum.ToString();
            CheckWinCondition();
        }
        // Кнопка "Отмена"
        private void BtnBack_Click(object sender, EventArgs e)
        {
            if (moveHistory.Count == 0) return;

            var lastMove = moveHistory.Pop();
            var cell = dataGridView1.Rows[lastMove.Row].Cells[lastMove.Col];

            cell.Value = lastMove.Value;
            playableBoard[lastMove.Row, lastMove.Col] = lastMove.BoardValue;
            cell.Style.ForeColor = lastMove.ForeColor;
            cell.Style.Font = lastMove.Font;
        }
        // Проверка победы
        private void CheckWinCondition()
        {
            for (int r = 0; r < 9; r++)
            {
                for (int c = 0; c < 9; c++)
                {
                    if (playableBoard[r, c] != solutionBoard[r, c])
                        return;
                }

            }


            gameTimer.Stop();

            int currentLevelId = GetLevelIdByCells(currentDifficultyCells);
            int finalScore = CalculateAndShowStats(currentLevelId);

            SaveGameResultToDatabase(finalScore);

            pnlOverlay.Visible = true;
            pnlOverlay.BringToFront();
            pnlVictoryCard.BringToFront();

            StartVictoryAnimation();
        }

        private int GetLevelIdByCells(int cellsToRemove)
        {
            switch (cellsToRemove)
            {
                case 30: return 1; // Легкий
                case 40: return 2; // Средний
                case 48: return 3; // Сложный
                case 54: return 4; // Эксперт
                case 58: return 5; // Мастер
                case 62: return 6; // Эпический
                default: return 1;
            }
        }

        private int CalculateAndShowStats(int levelId)
        {
            int basePoints = 0;
            string difficultyName = "";

            switch (levelId)
            {
                case 1: basePoints = 100; difficultyName = "Легкий"; break;
                case 2: basePoints = 200; difficultyName = "Средний"; break;
                case 3: basePoints = 350; difficultyName = "Сложный"; break;
                case 4: basePoints = 500; difficultyName = "Эксперт"; break;
                case 5: basePoints = 750; difficultyName = "Мастер"; break;
                case 6: basePoints = 1000; difficultyName = "Эпический"; break;
            }

            // Штрафы (время и ошибки)
            int timePenalty = elapsedSeconds / 10;
            int errorPenalty = errorCount * 50;
            int finalScore = Math.Max(0, basePoints - timePenalty - errorPenalty);

            lblWinTime.Text = $"Время: {lblTimer.Text}";
            lblWinErrors.Text = $"Ошибки: {errorCount} / 3";

            lblStatLevel.Text = difficultyName;
            lblStatTime.Text = $"{elapsedSeconds / 60:D2}:{elapsedSeconds % 60:D2}";
            lblStatScore.Text = finalScore.ToString();

            // Запросы к БД для получения Серии и Турнира
            if (currentUserId == 0) // Если гость
            {
                lblStatSeries.Text = "-";
                lblTournPlace.Text = "Гость не участвует";
                lblTournScore.Text = "-";
            }
            else
            {
                using (var db = new SudokuContext())
                {
                    try
                    {
                        var userSeries = db.Series.FirstOrDefault(s => s.UserId == currentUserId);
                        lblStatSeries.Text = userSeries != null ? userSeries.CurrentCount.ToString() : "0";

                        // 2. Турнир
                        DateOnly today = DateOnly.FromDateTime(DateTime.Now);

                        var activeTournament = db.Tournaments
                            .FirstOrDefault(t => today >= t.StartDate && today <= t.EndDate);

                        if (activeTournament != null)
                        {
                            // Считаем, сколько людей решили быстрее нас
                            var fasterCount = db.TournamentResults
                                .Count(tr => tr.TournamentId == activeTournament.Id && tr.SolutionTime < TimeSpan.FromSeconds(elapsedSeconds));

                            lblTournPlace.Text = $"{fasterCount + 1} место";
                            lblTournScore.Text = $"+{finalScore}";
                        }
                        else
                        {
                            lblTournPlace.Text = "Нет активного турнира";
                            lblTournScore.Text = "-";
                        }
                    }
                    catch
                    {
                        lblStatSeries.Text = "-";
                        lblTournPlace.Text = "-";
                        lblTournScore.Text = "-";
                    }
                }
            }

            return finalScore;
        }
        private void SaveGameResultToDatabase(int score)
        {
            if (currentUserId == 0) return; // Гости не сохраняются

            using (var db = new SudokuContext())
            {
                try
                {
                    // 1. Обновляем таблицу series (серия)
                    var userSeries = db.Series.FirstOrDefault(s => s.UserId == currentUserId);
                    if (userSeries == null)
                    {
                        userSeries = new Series { UserId = currentUserId, CurrentCount = 1, MaxCount = 1 };
                        db.Series.Add(userSeries);
                    }
                    else
                    {
                        userSeries.CurrentCount += 1;
                        if (userSeries.CurrentCount > userSeries.MaxCount)
                            userSeries.MaxCount = userSeries.CurrentCount;
                    }

                    // 2. Записываем в турнир (если он идет)
                    DateOnly today = DateOnly.FromDateTime(DateTime.Now);

                    var activeTournament = db.Tournaments
                        .FirstOrDefault(t => today >= t.StartDate && today <= t.EndDate);

                    if (activeTournament != null)
                    {
                        var result = new TournamentResult
                        {
                            UserId = currentUserId,
                            TournamentId = activeTournament.Id,
                            SolutionTime = TimeSpan.FromSeconds(elapsedSeconds),
                            IsSolved = true
                        };
                        db.TournamentResults.Add(result);
                    }

                    db.SaveChanges();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка сохранения: {ex.Message}");
                }
            }
        }
    }
}
