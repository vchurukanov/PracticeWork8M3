using Microsoft.EntityFrameworkCore;
using PracticeWork8.Models;
using System;
using System.IO;

namespace PracticeWork8.Data;

public class AppDbContext : DbContext
{
    public DbSet<Owner> Owners { get; set; }

    public DbSet<RealEstateObject> RealEstateObjects { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        string folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "PracticeWork8"
        );

        Directory.CreateDirectory(folder);

        string databasePath = Path.Combine(folder, "realestate.db");

        optionsBuilder.UseSqlite($"Data Source={databasePath}");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Owner>()
            .HasMany(o => o.RealEstateObjects)
            .WithOne(r => r.Owner)
            .HasForeignKey(r => r.OwnerId);

        base.OnModelCreating(modelBuilder);
    }
}