using demoASP.Models;
using Microsoft.EntityFrameworkCore;


public class MedManagerContext : DbContext
{
    public MedManagerContext(DbContextOptions<MedManagerContext> options)
        : base(options)
    {
    }

    public DbSet<Patient> Patients { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configuration spécifique MariaDB
        modelBuilder.Entity<Patient>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();

            // Index unique sur email
            entity.HasIndex(e => e.Email).IsUnique();

            // Configuration des types de colonnes MariaDB
            entity.Property(e => e.Nom)
                .HasColumnType("varchar(50)")
                .HasCharSet("utf8mb4")
                .HasCollation("utf8mb4_unicode_ci");

            entity.Property(e => e.Prenom)
                .HasColumnType("varchar(50)")
                .HasCharSet("utf8mb4")
                .HasCollation("utf8mb4_unicode_ci");

            entity.Property(e => e.Email)
                .HasColumnType("varchar(100)");

            entity.Property(e => e.DateNaissance)
                .HasColumnType("date");

            entity.Property(e => e.DateCreation)
                .HasColumnType("datetime")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");
        });
    }

    // Méthode pour seed data
    public void SeedData()
    {
        if (!Patients.Any())
        {
            Patients.AddRange(
                new Patient
                {
                    Nom = "Dupont",
                    Prenom = "Jean",
                    DateNaissance = new DateTime(1980, 5, 15),
                    Email = "jean.dupont@email.com"
                },
                new Patient
                {
                    Nom = "Martin",
                    Prenom = "Marie",
                    DateNaissance = new DateTime(1992, 8, 20),
                    Email = "marie.martin@email.com"
                }
            );
            SaveChanges();
        }
    }
}