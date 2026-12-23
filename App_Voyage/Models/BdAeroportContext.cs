using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace App_Voyage.Models;

public partial class BdAeroportContext : DbContext
{
    public BdAeroportContext()
    {
    }

    public BdAeroportContext(DbContextOptions<BdAeroportContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Avion> Avions { get; set; }

    public virtual DbSet<Pilote> Pilotes { get; set; }

    public virtual DbSet<Vol> Vols { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=BD_Aeroport;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Avion>(entity =>
        {
            entity.HasKey(e => e.NumAv).HasName("PK__Avion__79A9DE201D0CA5A5");

            entity.ToTable("Avion");

            entity.Property(e => e.NumAv)
                .ValueGeneratedNever()
                .HasColumnName("Num_Av");
            entity.Property(e => e.Localisation)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.NomAv)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Nom_Av");
        });

        modelBuilder.Entity<Pilote>(entity =>
        {
            entity.HasKey(e => e.NumPil).HasName("PK__Pilote__E6B5042C6622C9DA");

            entity.ToTable("Pilote");

            entity.Property(e => e.NumPil)
                .ValueGeneratedNever()
                .HasColumnName("Num_Pil");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.NomPil)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Nom_Pil");
            entity.Property(e => e.NumTel)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("Num_tel");
            entity.Property(e => e.PrenomPil)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Prenom_Pil");
            entity.Property(e => e.Salaire).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.VilleDomicile)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Ville_Domicile");
        });

        modelBuilder.Entity<Vol>(entity =>
        {
            entity.HasKey(e => e.NumVol).HasName("PK__Vol__E678DC58C252A788");

            entity.ToTable("Vol");

            entity.Property(e => e.NumVol)
                .ValueGeneratedNever()
                .HasColumnName("Num_Vol");
            entity.Property(e => e.DateArrivee)
                .HasColumnType("datetime")
                .HasColumnName("Date_arrivee");
            entity.Property(e => e.DateDepart)
                .HasColumnType("datetime")
                .HasColumnName("Date_depart");
            entity.Property(e => e.NumAv).HasColumnName("Num_Av");
            entity.Property(e => e.NumPil).HasColumnName("Num_Pil");
            entity.Property(e => e.VilleArrivee)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Ville_Arrivee");
            entity.Property(e => e.VilleDepart)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Ville_Depart");

            entity.HasOne(d => d.NumAvNavigation).WithMany(p => p.Vols)
                .HasForeignKey(d => d.NumAv)
                .HasConstraintName("FK__Vol__Num_Av__4F7CD00D");

            entity.HasOne(d => d.NumPilNavigation).WithMany(p => p.Vols)
                .HasForeignKey(d => d.NumPil)
                .HasConstraintName("FK__Vol__Num_Pil__4E88ABD4");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
