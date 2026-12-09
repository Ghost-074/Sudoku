using System;
using System.Collections.Generic;

namespace Sudoku.Models;

public partial class Level
{
    public int Id { get; set; }

    public string LevelName { get; set; } = null!;

    public virtual ICollection<Sudoku> Sudokus { get; set; } = new List<Sudoku>();
}
