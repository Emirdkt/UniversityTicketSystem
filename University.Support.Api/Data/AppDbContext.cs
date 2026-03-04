using Microsoft.EntityFrameworkCore;
using University.Support.Api.Models;

namespace University.Support.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    // 🔹 Kullanıcılar (AuthController bunu kullanıyor)
    public DbSet<AppUser> AppUsers => Set<AppUser>();

    // 🔹 Ticket sistemi
    public DbSet<Ticket> Tickets => Set<Ticket>();
    public DbSet<TicketMessage> TicketMessages => Set<TicketMessage>();

    // 🔹 Envanter / Zimmet
    public DbSet<Asset> Assets => Set<Asset>();
    public DbSet<AssetAssignment> AssetAssignments => Set<AssetAssignment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // 🔹 AppUser: UPN unique
        modelBuilder.Entity<AppUser>()
            .HasIndex(x => x.Upn)
            .IsUnique();

        // 🔹 TicketNo unique
        modelBuilder.Entity<Ticket>()
            .HasIndex(x => x.TicketNo)
            .IsUnique();

        // 🔹 Ticket → Messages ilişkisi
        modelBuilder.Entity<Ticket>()
            .HasMany(t => t.Messages)
            .WithOne(m => m.Ticket!)
            .HasForeignKey(m => m.TicketId);

        // 🔹 Asset → Assignments ilişkisi
        modelBuilder.Entity<Asset>()
            .HasMany(a => a.Assignments)
            .WithOne(a => a.Asset!)
            .HasForeignKey(a => a.AssetId);

        // 🔹 Asset SerialNo unique
        modelBuilder.Entity<Asset>()
            .HasIndex(a => a.SerialNo)
            .IsUnique();
    }
}
