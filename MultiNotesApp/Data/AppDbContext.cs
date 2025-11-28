using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MultiNotesApp.Enums;
using MultiNotesApp.Models;

namespace MultiNotesApp.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Note> Notes { get; set; }
        public DbSet<NoteHistory> NoteHistory { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public AppDbContext(string connectionString) : base(new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(connectionString).Options)
        { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().ToTable("Users");
            modelBuilder.Entity<Note>().ToTable("Notes");
            modelBuilder.Entity<NoteHistory>().ToTable("NoteHistory");

            modelBuilder.Entity<User>()
                .HasKey(u => u.Id);
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Login)
                .IsUnique();

            modelBuilder.Entity<Note>()
                .HasKey(n => n.Id);
            modelBuilder.Entity<Note>()
                .HasOne(n => n.CreatedBy)
                .WithMany()
                .HasForeignKey(n => n.CreatedById)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();
            modelBuilder.Entity<Note>()
                .HasOne(n => n.AssignedTo)
                .WithMany()
                .HasForeignKey(n => n.AssignedToId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();

            modelBuilder.Entity<Note>()
                .Property(n => n.Status)
                .HasConversion(
                    v => v.ToString(), 
                    v => Enum.Parse<NoteStatus>(v) 
                );

            modelBuilder.Entity<NoteHistory>()
                .HasKey(nh => nh.Id);
            modelBuilder.Entity<NoteHistory>()
                .HasOne(nh => nh.Note)
                .WithMany()
                .HasForeignKey(nh => nh.NoteId)
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();
            modelBuilder.Entity<NoteHistory>()
                .HasOne(nh => nh.User)
                .WithMany()
                .HasForeignKey(nh => nh.UserId)
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();

            modelBuilder.Entity<NoteHistory>()
                .Property(nh => nh.OldData)
                .HasColumnType("TEXT")
                .IsRequired(false);
            modelBuilder.Entity<NoteHistory>()
                .Property(nh => nh.NewData)
                .HasColumnType("TEXT")
                .IsRequired(false);

            modelBuilder.Entity<NoteHistory>()
                .Property(nh => nh.Action)
                .HasConversion(
                    v => v.ToString().ToLower(),
                    v => Enum.Parse<NoteAction>(v, true)
                );
        }
    }
}
