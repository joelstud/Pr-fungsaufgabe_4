using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Prüfungsaufgabe_4.Models;

public partial class MyDbContext : DbContext
{
    public MyDbContext()
    {
    }

    public MyDbContext(DbContextOptions<MyDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Multimedium> Multimedia { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=localhost\\SQLEXPRESS;Database=MultimediaDB;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Multimedium>(entity =>
        {
            entity.HasKey(e => e.MultimediaId).HasName("PK__Multimed__35412A6978A4CB98");

            entity.Property(e => e.MultimediaId).HasColumnName("MultimediaID");
            entity.Property(e => e.Preis).HasColumnType("decimal(6, 2)");
            entity.Property(e => e.Titel).HasMaxLength(100);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
