using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Sudoku.Models;

public partial class TournamentResult
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int TournamentId { get; set; }

    public TimeSpan? SolutionTime { get; set; }

    [Column("score")]
    public int Score { get; set; }

    public virtual Tournament Tournament { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
