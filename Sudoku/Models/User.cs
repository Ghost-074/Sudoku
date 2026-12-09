using System;
using System.Collections.Generic;

namespace Sudoku.Models;

public partial class User
{
    public int Id { get; set; }

    public string Login { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public string Phone { get; set; } = null!;

    public virtual ICollection<DailySeries> DailySeries { get; set; } = new List<DailySeries>();

    public virtual ICollection<Series> Series { get; set; } = new List<Series>();

    public virtual ICollection<Sefe> Seves { get; set; } = new List<Sefe>();

    public virtual ICollection<TournamentResult> TournamentResults { get; set; } = new List<TournamentResult>();
}
