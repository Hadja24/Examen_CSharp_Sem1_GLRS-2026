using WebAppInscription.Models;
using Microsoft.EntityFrameworkCore;


namespace WebAppInscription.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Etudiant> Etudiants { get; set; }
        public DbSet<Inscription> Inscriptions { get; set; }
        public DbSet<AnneeScolaire> AnneeScolaires { get; set; }
        public DbSet<Classe> Classes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuration des relations
            modelBuilder.Entity<Inscription>()
                .HasOne(i => i.Etudiant)
                .WithMany(e => e.Inscriptions)
                .HasForeignKey(i => i.EtudiantId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Inscription>()
                .HasOne(i => i.AnneeScolaire)
                .WithMany(a => a.Inscriptions)
                .HasForeignKey(i => i.AnneeScolaireId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Inscription>()
                .HasOne(i => i.Classe)
                .WithMany(c => c.Inscriptions)
                .HasForeignKey(i => i.ClasseId)
                .OnDelete(DeleteBehavior.Restrict);

            // Seed data
            modelBuilder.Entity<AnneeScolaire>().HasData(
                new AnneeScolaire 
                { 
                    Id = 1, 
                    Code = "2023-2024", 
                    Libelle = "Année scolaire 2023-2024",
                    Statut = Statut.CLOTUREE 
                },
                new AnneeScolaire 
                { 
                    Id = 2, 
                    Code = "2024-2025", 
                    Libelle = "Année scolaire 2024-2025",
                    Statut = Statut.CLOTUREE
                },
                new AnneeScolaire 
                { 
                    Id = 3, 
                    Code = "2025-2026", 
                    Libelle = "Année scolaire 2025-2026",
                    Statut = Statut.EN_COURS 
                }
            );

            modelBuilder.Entity<Classe>().HasData(
                new Classe { Id = 1, Code = "CA123", Libelle = "MOSIEF" },
                new Classe { Id = 2, Code = "CA234", Libelle = "EMAIE" },
                new Classe { Id = 3, Code = "CA456", Libelle = "GLRS" },
                new Classe { Id = 4, Code = "CA567", Libelle = "ETSE" },
                new Classe { Id = 5, Code = "CA459", Libelle = "IAGE A" },
                new Classe { Id = 6, Code = "CA899", Libelle = "IAGE B" },
                new Classe { Id = 7, Code = "CA346", Libelle = "TTL" }
            );

            modelBuilder.Entity<Etudiant>().HasData(
                new Etudiant { Id = 1, Matricule = "ET001", Nom = "BAH", Prenom = "Hadja Oumou Koultoumi" },
                new Etudiant { Id = 2, Matricule = "ET002", Nom = "GUEYE", Prenom = "Mame Khary" },
                new Etudiant { Id = 3, Matricule = "ET003", Nom = "BA", Prenom = "Dieynaba" },
                new Etudiant { Id = 4, Matricule = "ET004", Nom = "DIAGNE", Prenom = "Marie" },
                new Etudiant { Id = 5, Matricule = "ET005", Nom = "NDOYE", Prenom = "Ndeye Oumy" }
            );
        }
    }
}