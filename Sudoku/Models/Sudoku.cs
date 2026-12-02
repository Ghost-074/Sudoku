using System;
using System.Collections.Generic;

namespace Sudoku.Models;

public partial class Sudoku
{
    public int Id { get; set; }

    public string FilePath { get; set; } = null!;

    public int LevelId { get; set; }

    public virtual ICollection<DailySudoku> DailySudokus { get; set; } = new List<DailySudoku>();

    public virtual Level Level { get; set; } = null!;

    public virtual ICollection<Sefe> Seves { get; set; } = new List<Sefe>();
}
