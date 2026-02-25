using DeskFlow.Models;
using Microsoft.EntityFrameworkCore;

namespace DeskFlow.Data;

public class DeskFlowDbContext : DbContext
{
    public DeskFlowDbContext(DbContextOptions<DeskFlowDbContext> options) : base(options) { }

    public required DbSet<User> Users { get; set; }
    public required DbSet<Ticket> Tickets { get; set; }
    public required DbSet<Category> Categories { get; set; }
    public required DbSet<Comment> Comments { get; set; }
    public required DbSet<TicketHistory> TicketHistories { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User Configuration
        modelBuilder.Entity<User>()
            .HasMany(u => u.TicketsCreated)
            .WithOne(t => t.Creator)
            .HasForeignKey(t => t.CreatorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<User>()
            .HasMany(u => u.TicketsAssigned)
            .WithOne(t => t.AssignedTo)
            .HasForeignKey(t => t.AssignedToId)
            .OnDelete(DeleteBehavior.SetNull);

        // Ticket Configuration
        modelBuilder.Entity<Ticket>()
            .HasMany(t => t.Comments)
            .WithOne(c => c.Ticket)
            .HasForeignKey(c => c.TicketId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Ticket>()
            .HasMany(t => t.Histories)
            .WithOne(th => th.Ticket)
            .HasForeignKey(th => th.TicketId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Ticket>()
            .HasOne(t => t.Category)
            .WithMany(c => c.Tickets)
            .HasForeignKey(t => t.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        // Comment Configuration
        modelBuilder.Entity<Comment>()
            .HasOne(c => c.Author)
            .WithMany(u => u.Comments)
            .HasForeignKey(c => c.AuthorId)
            .OnDelete(DeleteBehavior.Restrict);

        // TicketHistory Configuration
        modelBuilder.Entity<TicketHistory>()
            .HasOne(th => th.User)
            .WithMany(u => u.TicketHistories)
            .HasForeignKey(th => th.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        // Indices for better query performance
        modelBuilder.Entity<Ticket>()
            .HasIndex(t => t.Status);
        
        modelBuilder.Entity<Ticket>()
            .HasIndex(t => t.Priority);
        
        modelBuilder.Entity<Ticket>()
            .HasIndex(t => t.CreatorId);
        
        modelBuilder.Entity<Ticket>()
            .HasIndex(t => t.AssignedToId);

        modelBuilder.Entity<Comment>()
            .HasIndex(c => c.TicketId);

        modelBuilder.Entity<TicketHistory>()
            .HasIndex(th => th.TicketId);
    }
}
