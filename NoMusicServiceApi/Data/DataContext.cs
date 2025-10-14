using Microsoft.EntityFrameworkCore;
using NoMusicAppApi.Models;
using NoMusicAppApi.Services;

namespace NoMusicAppApi.Data;

public class DataContext : DbContext
{
    public DataContext(DbContextOptions<DataContext> options) : base(options) { }

    public DbSet<Song> Songs { get; set; }
    public DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(u => u.Id);
            entity
                .Property(u => u.Username)
                .IsRequired()
                .HasMaxLength(100);
            entity
                .Property(u => u.Role)
                .HasConversion<string>(); // converts enum (int) to string
        });

        base.OnModelCreating(modelBuilder);
    }
}
