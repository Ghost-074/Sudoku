using System;
using System.Collections.Generic;

namespace Sudoku.Models;

public partial class DailySudoku
{
    public int Id { get; set; }

    public int SudokuId { get; set; }

    public DateOnly Date { get; set; }

    public string? SavePath { get; set; }

    public virtual ICollection<DailySeries> DailySeries { get; set; } = new List<DailySeries>();

    public virtual Sudoku Sudoku { get; set; } = null!;
}
