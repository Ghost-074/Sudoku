using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Sudoku.Models;

public partial class SudokuContext : DbContext
{
    public SudokuContext()
    {
    }

    public SudokuContext(DbContextOptions<SudokuContext> options)
        : base(options)
    {
    }

    public virtual DbSet<DailySeries> DailySeries { get; set; }

    public virtual DbSet<DailySudoku> DailySudokus { get; set; }

    public virtual DbSet<Level> Levels { get; set; }

    public virtual DbSet<Sefe> Seves { get; set; }

    public virtual DbSet<Series> Series { get; set; }

    public virtual DbSet<Sudoku> Sudokus { get; set; }

    public virtual DbSet<Tournament> Tournaments { get; set; }

    public virtual DbSet<TournamentResult> TournamentResults { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=Sudoku;Username=postgres;Password=1111");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DailySeries>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("daily_series_pkey");

            entity.ToTable("daily_series");

            entity.HasIndex(e => e.DailySudokuId, "idx_daily_series_daily");

            entity.HasIndex(e => e.UserId, "idx_daily_series_user");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.DailySudokuId).HasColumnName("daily_sudoku_id");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.DailySudoku).WithMany(p => p.DailySeries)
                .HasForeignKey(d => d.DailySudokuId)
                .HasConstraintName("fk_daily_series_daily");

            entity.HasOne(d => d.User).WithMany(p => p.DailySeries)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("fk_daily_series_user");
        });

        modelBuilder.Entity<DailySudoku>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("daily_sudoku_pkey");

            entity.ToTable("daily_sudoku");

            entity.HasIndex(e => e.SudokuId, "idx_daily_sudoku_sudoku");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Date).HasColumnName("date");
            entity.Property(e => e.SavePath)
                .HasMaxLength(255)
                .HasColumnName("save_path");
            entity.Property(e => e.SudokuId).HasColumnName("sudoku_id");

            entity.HasOne(d => d.Sudoku).WithMany(p => p.DailySudokus)
                .HasForeignKey(d => d.SudokuId)
                .HasConstraintName("fk_daily_sudoku_sudoku");
        });

        modelBuilder.Entity<Level>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("levels_pkey");

            entity.ToTable("levels");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.LevelName)
                .HasMaxLength(50)
                .HasColumnName("level_name");
        });

        modelBuilder.Entity<Sefe>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("seves_pkey");

            entity.ToTable("seves");

            entity.HasIndex(e => e.SudokuId, "idx_seves_sudoku");

            entity.HasIndex(e => e.UserId, "idx_seves_user");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.FilePath)
                .HasMaxLength(255)
                .HasColumnName("file_path");
            entity.Property(e => e.SaveTime)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("save_time");
            entity.Property(e => e.SudokuId).HasColumnName("sudoku_id");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.Sudoku).WithMany(p => p.Seves)
                .HasForeignKey(d => d.SudokuId)
                .HasConstraintName("fk_seves_sudoku");

            entity.HasOne(d => d.User).WithMany(p => p.Seves)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("fk_seves_user");
        });

        modelBuilder.Entity<Series>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("series_pkey");

            entity.ToTable("series");

            entity.HasIndex(e => e.UserId, "idx_series_user");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CurrentCount)
                .HasDefaultValue(0)
                .HasColumnName("current_count");
            entity.Property(e => e.MaxCount)
                .HasDefaultValue(0)
                .HasColumnName("max_count");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.User).WithMany(p => p.Series)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("fk_series_user");
        });

        modelBuilder.Entity<Sudoku>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("sudokus_pkey");

            entity.ToTable("sudokus");

            entity.HasIndex(e => e.LevelId, "idx_sudokus_level");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.FilePath)
                .HasMaxLength(255)
                .HasColumnName("file_path");
            entity.Property(e => e.LevelId).HasColumnName("level_id");

            entity.HasOne(d => d.Level).WithMany(p => p.Sudokus)
                .HasForeignKey(d => d.LevelId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_sudoku_level");
        });

        modelBuilder.Entity<Tournament>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("tournaments_pkey");

            entity.ToTable("tournaments");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.EndDate).HasColumnName("end_date");
            entity.Property(e => e.NameTournament)
                .HasMaxLength(100)
                .HasColumnName("name_tournament");
            entity.Property(e => e.StartDate).HasColumnName("start_date");
        });

        modelBuilder.Entity<TournamentResult>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("tournament_results_pkey");

            entity.ToTable("tournament_results");

            entity.HasIndex(e => e.TournamentId, "idx_tr_result_tournament");

            entity.HasIndex(e => e.UserId, "idx_tr_result_user");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.IsSolved)
                .HasDefaultValue(false)
                .HasColumnName("is_solved");
            entity.Property(e => e.SolutionTime).HasColumnName("solution_time");
            entity.Property(e => e.TournamentId).HasColumnName("tournament_id");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.Tournament).WithMany(p => p.TournamentResults)
                .HasForeignKey(d => d.TournamentId)
                .HasConstraintName("fk_tr_result_tournament");

            entity.HasOne(d => d.User).WithMany(p => p.TournamentResults)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("fk_tr_result_user");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("users_pkey");

            entity.ToTable("users");

            entity.HasIndex(e => e.Login, "users_login_key").IsUnique();

            entity.HasIndex(e => e.Phone, "users_phone_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Login)
                .HasMaxLength(50)
                .HasColumnName("login");
            entity.Property(e => e.PasswordHash)
                .HasMaxLength(255)
                .HasColumnName("password_hash");
            entity.Property(e => e.Phone)
                .HasMaxLength(20)
                .HasColumnName("phone");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
