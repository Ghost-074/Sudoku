using System;
using System.Collections.Generic;

namespace Sudoku.Models;

public partial class TournamentResult
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int TournamentId { get; set; }

    public TimeSpan? SolutionTime { get; set; }

    public bool? IsSolved { get; set; }

    public virtual Tournament Tournament { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
