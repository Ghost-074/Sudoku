using System;
using System.Collections.Generic;

namespace Sudoku.Models;

public partial class Tournament
{
    public int Id { get; set; }

    public string NameTournament { get; set; } = null!;

    public DateOnly StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public virtual ICollection<TournamentResult> TournamentResults { get; set; } = new List<TournamentResult>();
}
