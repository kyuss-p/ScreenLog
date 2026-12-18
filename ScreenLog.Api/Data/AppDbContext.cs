using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using ScreenLog.Api.Models;

namespace ScreenLog.Api.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users => Set<User>();
        public DbSet<MediaItem> MediaItems => Set<MediaItem>();
        public DbSet<WatchlistEntry> WatchlistEntries => Set<WatchlistEntry>();

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) 
        {
             
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();
            modelBuilder.Entity<User>().HasIndex(u => u.Username).IsUnique();
            modelBuilder.Entity<WatchlistEntry>().HasIndex(e => new { e.UserId, e.MediaItemId }).IsUnique();
            modelBuilder.Entity<MediaItem>().Property(t => t.Type).HasConversion<string>();
            modelBuilder.Entity<WatchlistEntry>().Property(s => s.Status).HasConversion<string>();
        }
    }
}
