using Sudoku.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Sudoku
{
    public partial class LeaderboardForm : Form
    {
        private int currentUserId;
        public LeaderboardForm(int UserId)
        {
            InitializeComponent();
            currentUserId = UserId;
            LoadLeaderboard();
        }

        private void LoadLeaderboard()
        {
            using (var db = new SudokuContext())
            {
                try
                {
                    DateOnly today = DateOnly.FromDateTime(DateTime.Now);
                    var activeTournament = db.Tournaments
                            .FirstOrDefault(t => today >= t.StartDate && today <= t.EndDate);

                    if (activeTournament == null)
                    {
                        lblTournamentInfo.Text = "Активных турниров нет.";
                        dgvLeaderboard.Visible = false;
                        return;
                    }

                    lblTournamentInfo.Text = $"{activeTournament.NameTournament}\n({activeTournament.StartDate:dd.MM.yyyy}" +
                        $"- {activeTournament.EndDate:dd.MM.yyyy})";

                    var leaderboardData = db.TournamentResults
                        .Where(tr => tr.TournamentId == activeTournament.Id)
                        .GroupBy(tr => tr.UserId)
                        .Select(g => new
                        {
                            UserId = g.Key,
                            TotalScore = g.Sum(x => x.Score)
                        })
                        .OrderByDescending(x => x.TotalScore)
                        .ToList();

                    var users = db.Users.ToDictionary(u => u.Id, u => u.Login);

                    dgvLeaderboard.Rows.Clear();

                    var myData = leaderboardData.FirstOrDefault(g => g.UserId == currentUserId);

                    lblMyTotalScore.Text = myData != null ? myData.TotalScore.ToString() : "0";

                    int place = 1;
                    foreach (var item in leaderboardData)
                    {
                        string nickname = users.ContainsKey(item.UserId) ? users[item.UserId] : "Неизвестный";

                        int rowIndex = dgvLeaderboard.Rows.Add(place, nickname, item.TotalScore);

                        if (item.UserId == currentUserId)
                        {
                            dgvLeaderboard.Rows[rowIndex].DefaultCellStyle.BackColor = Color.LightSkyBlue;
                            dgvLeaderboard.Rows[rowIndex].DefaultCellStyle.Font = new Font(dgvLeaderboard.Font, FontStyle.Bold);
                        }

                        place++;
                    }

                    if (dgvLeaderboard.Rows.Count == 0)
                    {
                        dgvLeaderboard.Rows.Add("-", "Пока нет результатов. Станьте первым!", "-");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка загрузки таблицы: {ex.Message}");
                }
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void LeaderboardForm_Load(object sender, EventArgs e)
        {

        }
    }
}
