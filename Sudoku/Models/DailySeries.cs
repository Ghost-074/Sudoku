using System;
using System.Collections.Generic;

namespace Sudoku.Models;

public partial class DailySeries
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int DailySudokuId { get; set; }

    public virtual DailySudoku DailySudoku { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
