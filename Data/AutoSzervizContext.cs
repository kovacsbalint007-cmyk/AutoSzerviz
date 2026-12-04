using System;
using System.Collections.Generic;
using AutoSzerviz.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoSzerviz.Data;

public partial class AutoSzervizContext : DbContext
{
    public AutoSzervizContext(DbContextOptions<AutoSzervizContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Autok> Autok { get; set; }

    public virtual DbSet<Munkalapok> Munkalapok { get; set; }

    public virtual DbSet<Ugyfelek> Ugyfelek { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Autok>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Autok__3214EC075BE228BC");

            entity.HasIndex(e => e.Rendszam, "UQ_Autok_Rendszam").IsUnique();

            entity.Property(e => e.KepUrl).HasMaxLength(250);
            entity.Property(e => e.Marka).HasMaxLength(50);
            entity.Property(e => e.Modell).HasMaxLength(50);
            entity.Property(e => e.Rendszam).HasMaxLength(15);

            entity.HasOne(d => d.Ugyfel).WithMany(p => p.Autok)
                .HasForeignKey(d => d.UgyfelId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Autok_Ugyfelek");
        });

        modelBuilder.Entity<Munkalapok>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Munkalap__3214EC0732AF06DB");

            entity.Property(e => e.Ar).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Leiras).HasMaxLength(250);

            entity.HasOne(d => d.Auto).WithMany(p => p.Munkalapok)
                .HasForeignKey(d => d.AutoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Munkalapok_Autok");
        });

        modelBuilder.Entity<Ugyfelek>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Ugyfelek__3214EC07BB19EB71");

            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.Nev).HasMaxLength(100);
            entity.Property(e => e.Telefonszam).HasMaxLength(30);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
