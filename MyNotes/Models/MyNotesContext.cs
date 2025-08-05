using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace MyNotes.Models;

public partial class MyNotesContext : DbContext
{
    public MyNotesContext()
    {
    }

    public MyNotesContext(DbContextOptions<MyNotesContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Mission> Missions { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=JOSHAER\\SQLEXPRESS;Initial Catalog=MyNotes;Integrated Security=True;Trust Server Certificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Mission>(entity =>
        {
            entity.Property(e => e.DeadLine).HasColumnType("datetime");
            entity.Property(e => e.Description)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.Title)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
