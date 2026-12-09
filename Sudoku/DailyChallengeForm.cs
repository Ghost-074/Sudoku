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
    public partial class DailyChallengeForm : Form
    {
        private int currentUserId;
        public event Action<DateOnly> OnPlayDailyRequested;

        public DailyChallengeForm(int userId)
        {
            InitializeComponent();
            currentUserId = userId;
            calendarDaily.MaxSelectionCount = 1;
            LoadCalendar();
        }

        private void LoadCalendar()
        {
            using (var db = new SudokuContext())
            {
                var playedDates = db.DailySeries
                    .Where(ds => ds.UserId == currentUserId)
                    .Select(ds => ds.DailySudoku.Date)
                    .ToList();


                calendarDaily.RemoveAllBoldedDates();
                foreach (var date in playedDates)
                {
                    calendarDaily.AddBoldedDate(date.ToDateTime(TimeOnly.MinValue));
                }
                calendarDaily.UpdateBoldedDates();
                lblStatus.Text = $"Сыграно дней: {playedDates.Count}";
            }
        }

        private void btnPlayDaily_Click_1(object sender, EventArgs e)
        {
            DateOnly chosenDate = DateOnly.FromDateTime(calendarDaily.SelectionStart);
            if (chosenDate > DateOnly.FromDateTime(DateTime.Now))
            {
                MessageBox.Show("Нельзя играть в будущем!"); return;
            }

            OnPlayDailyRequested?.Invoke(chosenDate);
            this.Close();
        }
    }
}
