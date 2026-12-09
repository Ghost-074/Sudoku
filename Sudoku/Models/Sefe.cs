using System;
using System.Collections.Generic;

namespace Sudoku.Models;

public partial class Sefe
{
    public int Id { get; set; }

    public int SudokuId { get; set; }

    public int UserId { get; set; }

    public string FilePath { get; set; } = null!;

    public DateTime? SaveTime { get; set; }

    public virtual Sudoku Sudoku { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
