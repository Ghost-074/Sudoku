using System;
using System.Collections.Generic;

namespace Sudoku.Models;

public partial class Series
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int? CurrentCount { get; set; }

    public int? MaxCount { get; set; }

    public virtual User User { get; set; } = null!;
}
