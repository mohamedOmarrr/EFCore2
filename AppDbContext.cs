using Microsoft.EntityFrameworkCore;
namespace efCore2;

public class AppDbContext : DbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(@"Server=.\SQLEXPRESS; Database=Efcore2; Trusted_Connection=True; TrustServerCertificate=True;");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
    DbSet<Organizer>? Organizers { get; set; }
    DbSet<Profile>? Profiles { get; set; }
    DbSet<Event>? Events { get; set; }
    DbSet<Attendee>? Attendees { get; set; }
    DbSet<Badge>? Badges { get; set; }
    DbSet<Registeration>? Registerations { get; set; }
}

