using Sudoku.Models;
using System.Runtime.Intrinsics.Arm;
using System.Text.Json;

namespace Sudoku
{

    public partial class Sudoku : Form
    {
        private int currentUserId;
        private string currentUserLogin;
        
        private int[,] solutionBoard = new int[9, 9];
        private int[,] playableBoard = new int[9, 9];
        private bool[,] isInitialCell = new bool[9, 9];

        private int currentDifficultyCells = 30;
        private int errorCount = 0;
        private int hintsLeft = 3;

        private bool isPencilMode = false;
        private Random rand = new Random();

        private Stack<MoveState> moveHistory = new Stack<MoveState>();
        private class MoveState
        {
            public int Row, Col;
            public string Value;
            public int BoardValue;
            public Color ForeColor;
            public Font Font;
        }
        private System.Windows.Forms.Timer gameTimer = new System.Windows.Forms.Timer();
        private int elapsedSeconds = 0;
        private bool isPaused = false;
        private Panel pnlPauseOverlay;
        

        public Sudoku(int userId, string userLogin)
        {
            InitializeComponent();
            SetupTimerAndPause();

            currentUserId = userId;
            currentUserLogin = userLogin;

            ConfigureInterfaceByRole();
            this.Text = $"Судоку - Игрок: {currentUserLogin}";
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

            this.Controls.Add(pnlPauseOverlay);
            pnlPauseOverlay.BringToFront();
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

        private void ConfigureInterfaceByRole()
        {
            if (currentUserId == 0)
            {
                lblUserStatus.Text = "Регистрация / Вход";

                btnSaveGame.Visible = false;

                btnTournament.Visible = false;
                btnDailyChallenge.Visible = false;
                btnLoadSavedGame.Visible = false;
            }
            else
            {
                lblUserStatus.Text = currentUserLogin;

                btnSaveGame.Visible = true;

                btnTournament.Visible = true;
                btnDailyChallenge.Visible = true;
                btnLoadSavedGame.Visible = true;
            }
        }
       

        private void Form1_Load(object sender, EventArgs e)
        {
            SetupSudokuGrid();
            BindEvents();
            GenerateNewGame(1);
        }
        
        private void BindEvents()
        {
            // Генерация игры по выбраной сложности
            btnEasy.Click += (s, e) => GenerateNewGame(1);
            btnAverage.Click += (s, e) => GenerateNewGame(40);
            btnDifficult.Click += (s, e) => GenerateNewGame(48);
            btnExpert.Click += (s, e) => GenerateNewGame(54);
            btnWorkshop.Click += (s, e) => GenerateNewGame(58);
            btnEpic.Click += (s, e) => GenerateNewGame(62);

            // Массив кнопок
            Button[] numButtons = { btn1, btn2, btn3, btn4, btn5, btn6, btn7, btn8, btn9 };
            for (int i = 0; i < numButtons.Length; i++)
            {
                int number = i + 1;
                numButtons[i].Click += (s, e) => EnterNumber(number);
            }
        }

        private void SetupSudokuGrid()
        {
            // Установка размеров и свойств dgv
            dataGridView1.ColumnCount = 9;
            dataGridView1.RowCount = 9;
            dataGridView1.ReadOnly = true;
            dataGridView1.MultiSelect = false;
            dataGridView1.ScrollBars = ScrollBars.None;

            // Скрываем системные заголовки
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.ColumnHeadersVisible = false;

            // Тонкие линии между клетками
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

            }

            e.Handled = true;
        }


        private void GenerateNewGame(int cellToRemove)
        {
            currentDifficultyCells = cellToRemove;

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

            hintsLeft = 3;
            point.Text = $"{hintsLeft}";
            errorCount = 0;
            lblNum_of_errors.Text = "Ошибки 0 /3";
            dataGridView1.Enabled = true;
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

            if(hintsLeft <= 0)
            {
                MessageBox.Show("У вас закончились подсказки!", 
                    "Внимание", 
                    MessageBoxButtons.OK, 
                    MessageBoxIcon.Warning);
                return;
            }

            hintsLeft--;
            point.Text = $"{hintsLeft}";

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
        private void btnPlayAgain_Click(object sender, EventArgs e)
        {
            pnlOverlay.Visible = false;
            errorCount = 0;
            lblNum_of_errors.Text = "Ошибки 0 /3";

            GenerateNewGame(currentDifficultyCells);
        }

        private void btnNewGame_Click(object sender, EventArgs e)
        {
            errorCount = 0;
            lblNum_of_errors.Text = "Ошибки 0 /3";

            GenerateNewGame(currentDifficultyCells);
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
                            var playerScore = db.TournamentResults
                                .Where(tr => tr.TournamentId == activeTournament.Id)
                                .GroupBy(tr => tr.UserId)
                                .Select(g => new
                                {
                                    UserId = g.Key,
                                    TotalScore = g.Sum(x => x.Score)
                                })
                                .ToList();

                            int passScore = playerScore
                                .Where(p => p.UserId == currentUserId)
                                .Select(p => p.TotalScore)
                                .FirstOrDefault();

                            int newTotalScore = passScore + finalScore;

                            int playersAhead = playerScore
                                .Count(p => p.UserId != currentUserId && p.TotalScore > newTotalScore);

                            int place = playersAhead + 1;

                            lblTournPlace.Text = $"{place} место";

                            lblTournScore.Text = $"{newTotalScore} +{finalScore}";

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

            using (var db = new SudokuContext())
            {
                try
                {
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

                    // Получаем или создаем турнир месяца
                    var monthlyTournament = GetOrCreateMonthlyTournament(db);

                    var result = new TournamentResult
                    {
                        UserId = currentUserId,
                        TournamentId = monthlyTournament.Id,
                        SolutionTime = TimeSpan.FromSeconds(elapsedSeconds),
                        Score = score
                    };
                    db.TournamentResults.Add(result);

                    db.SaveChanges();
                }
                catch (Exception ex)
                {
                    string realError = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                    MessageBox.Show($"Ошибка сохранения: {realError}", "Детали ошибки");
                }
            }
        }

        private Tournament GetOrCreateMonthlyTournament(SudokuContext db)
        {
            DateOnly today = DateOnly.FromDateTime(DateTime.Now);

            var tournament = db.Tournaments.FirstOrDefault
                (t => today >= t.StartDate && today <= t.EndDate);

            if (tournament == null)
            {
                var firstDay = new DateOnly(today.Year, today.Month, 1);
                var lastDay = firstDay.AddMonths(1).AddDays(-1);

                tournament = new Tournament
                {
                    NameTournament = $"Турнир {today:MMMM yyyy}",
                    StartDate = firstDay,
                    EndDate = lastDay,
                };

                db.Tournaments.Add(tournament);
                db.SaveChanges();
            }
            return tournament;
        }

        private void btnTournament_Click(object sender, EventArgs e)
        {
            gameTimer.Stop();
            bool wasPaused = isPaused;

            using (var leaderbordForm = new LeaderboardForm(currentUserId))
            {
                leaderbordForm.ShowDialog(this);
            }

            if (!wasPaused)
            {
                gameTimer.Start();
            }
        }




        private string SaveToFile(object data, string folderName)
        {
            string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, folderName);
            Directory.CreateDirectory(folder);
            string fileName = $"{Guid.NewGuid()}.json";
            string fullPath = Path.Combine(folder, fileName);
            File.WriteAllText(fullPath, JsonSerializer.Serialize(data));
            return fullPath;
        }

        private T LoadFromFile<T>(string filePath)
        {
            if (!File.Exists(filePath)) return default;
            return JsonSerializer.Deserialize<T>(File.ReadAllText(filePath));
        }

        private string BoardToString(int[,] board)
        {
            string result = "";
            for (int r = 0; r < 9; r++)
                for (int c = 0; c < 9; c++)
                    result += board[r, c].ToString();
            return result;
        }

        private void StringToBoard(string str, int[,] board)
        {
            int index = 0;
            for (int r = 0; r < 9; r++)
            {
                for (int c = 0; c < 9; c++)
                {
                    board[r, c] = int.Parse(str[index].ToString());
                    index++;
                }
            }
        }

        private void btnSaveGame_Click_1(object sender, EventArgs e)
        {

            var saveData = new PlayerSaveData
            {
                Puzzle = BoardToString(playableBoard),
                Solution = BoardToString(solutionBoard),
                CurrentState = BoardToString(playableBoard),
                ElapsedSeconds = elapsedSeconds,
                ErrorCount = errorCount,
                Difficulty = currentDifficultyCells,
                HintsLeft = hintsLeft
            };

            string filePath = SaveToFile(saveData, "PlayerSaves");

            using (var db = new SudokuContext())
            {
                try
                {
                    var newSudoku = new global::Sudoku.Models.Sudoku { FilePath = filePath, LevelId = GetLevelIdByCells(currentDifficultyCells) };
                    db.Sudokus.Add(newSudoku);
                    db.SaveChanges();

                    var newSave = new Sefe
                    {
                        UserId = currentUserId,
                        SudokuId = newSudoku.Id,
                        FilePath = filePath,
                        SaveTime = DateTime.Now
                    };

                    db.Seves.Add(newSave);
                    db.SaveChanges();

                    MessageBox.Show("Игра успешно сохранена! Вы можете вернуться к ней позже.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка сохранения: {ex.InnerException?.Message ?? ex.Message}");
                }
            }
        }
        private void btnLoadSavedGame_Click(object sender, EventArgs e)
        {
            using (var db = new SudokuContext())
            {
                var lastSave = db.Seves
                    .Where(s => s.UserId == currentUserId)
                    .OrderByDescending(s => s.SaveTime)
                    .FirstOrDefault();

                if (lastSave != null && File.Exists(lastSave.FilePath))
                {
                    var saveData = LoadFromFile<PlayerSaveData>(lastSave.FilePath);

                    if (saveData != null)
                    {
                        StringToBoard(saveData.Solution, solutionBoard);
                        StringToBoard(saveData.CurrentState, playableBoard);

                        for (int r = 0; r < 9; r++)
                        {
                            for (int c = 0; c < 9; c++)
                            {
                                isInitialCell[r, c] = playableBoard[r, c] != 0;
                            }
                        }

                        elapsedSeconds = saveData.ElapsedSeconds;
                        errorCount = saveData.ErrorCount;
                        currentDifficultyCells = saveData.Difficulty;

                        RenderBoard();
                        UpdateTimerLabel();
                        lblNum_of_errors.Text = $"Ошибки {errorCount} /3";
                        gameTimer.Start();
                        point.Text = $"{hintsLeft}";

                        lblModeDescription.Text = "Игра загружена из сохранения.";
                    }
                }
                else
                {
                    MessageBox.Show("Сохранений не найдено. Начинаем новую игру.");
                    GenerateNewGame(30);
                }
            }
        }

        private void btnDailyChallenge_Click_1(object sender, EventArgs e)
        {
            using (var dailyForm = new DailyChallengeForm(currentUserId))
            {
                dailyForm.OnPlayDailyRequested += (date) => LoadDailySudokuForDate(date);
                dailyForm.ShowDialog(this);
            }
        }

        private void LoadDailySudokuForDate(DateOnly targetDate)
        {
            using (var db = new SudokuContext())
            {
                try
                {
                    var dailyRecord = db.DailySudokus.FirstOrDefault(d => d.Date == targetDate);
                    SudokuFileData gameData = null;

                    int dailySudokuId = 0;

                    if (dailyRecord != null)
                    {
                        var sudokuRecord = db.Sudokus.Find(dailyRecord.SudokuId);
                        gameData = LoadFromFile<SudokuFileData>(sudokuRecord.FilePath);

                        dailySudokuId = dailyRecord.Id;
                    }
                    else
                    {
                        int seed = targetDate.Year * 10000 + targetDate.Month * 100 + targetDate.Day;
                        rand = new Random(seed);
                        GenerateNewGame(40);
                        gameTimer.Stop();

                        gameData = new SudokuFileData { Puzzle = BoardToString(playableBoard), Solution = BoardToString(solutionBoard) };
                        string filePath = SaveToFile(gameData, "DailySudokus");

                        var newSudoku = new global::Sudoku.Models.Sudoku { FilePath = filePath, LevelId = GetLevelIdByCells(currentDifficultyCells) };
                        db.Sudokus.Add(newSudoku);
                        db.SaveChanges();

                        var newDaily = new DailySudoku { SudokuId = newSudoku.Id, Date = targetDate };
                        db.DailySudokus.Add(newDaily);
                        db.SaveChanges();

                        dailySudokuId = newDaily.Id;
                    }

                    if (gameData != null)
                    {
                        StringToBoard(gameData.Solution, solutionBoard);
                        StringToBoard(gameData.Puzzle, playableBoard);

                        for (int r = 0; r < 9; r++)
                            for (int c = 0; c < 9; c++)
                                isInitialCell[r, c] = playableBoard[r, c] != 0;

                        RenderBoard();
                        errorCount = 0; elapsedSeconds = 0;
                        lblNum_of_errors.Text = "Ошибки 0 /3";
                        UpdateTimerLabel();
                        gameTimer.Start();
                        lblModeDescription.Text = $"Ежедневное испытание на {targetDate:dd.MM.yyyy}.";

                        if (!db.DailySeries.Any(s => s.UserId == currentUserId && s.DailySudokuId == dailySudokuId))
                        {
                            db.DailySeries.Add(new DailySeries { UserId = currentUserId, DailySudokuId = dailySudokuId });
                            db.SaveChanges();
                        }
                    }
                }
                catch (Exception ex)
                {
                    string realError = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                    MessageBox.Show($"Ошибка: {realError}");
                }
            }
        }

        
    }
    public class SudokuFileData
    {
        public string Puzzle { get; set; }
        public string Solution { get; set; }

    }
    public class PlayerSaveData
    {
        public string Puzzle { get; set; }
        public string Solution { get; set; }
        public string CurrentState { get; set; }
        public int ElapsedSeconds { get; set; }
        public int ErrorCount { get; set; }
        public int Difficulty { get; set; }
        public int HintsLeft { get; set; }
    }
}
