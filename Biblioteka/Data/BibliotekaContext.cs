using Microsoft.EntityFrameworkCore;
using Biblioteka.Models;

namespace Biblioteka.Data
{
    public class BibliotekaContext : DbContext
    {
        public DbSet<Ksiazka> Ksiazki { get; set; }
        public DbSet<Czytelnik> Czytelnicy { get; set; }
        public DbSet<Wypozyczenie> Wypozyczenia { get; set; }
        public DbSet<Administrator> Administratorzy { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // SQLite zamiast SQL Server
            optionsBuilder.UseSqlite("Data Source=Biblioteka.db");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Ksiazka>(entity =>
            {
                entity.HasKey(e => e.IdKsiazki);

                entity.Property(e => e.IdKsiazki)
                    .HasColumnName("id_ksiazki");

                entity.Property(e => e.Tytul)
                    .HasColumnName("tytul")
                    .HasMaxLength(255)
                    .IsRequired();

                entity.Property(e => e.Autor)
                    .HasColumnName("autor")
                    .HasMaxLength(255)
                    .IsRequired();

                entity.Property(e => e.RokWydania)
                    .HasColumnName("rok_wydania");

                entity.Property(e => e.Isbn)
                    .HasColumnName("ISBN")
                    .HasMaxLength(20);

                entity.HasIndex(e => e.Isbn)
                    .IsUnique();

                entity.Property(e => e.LiczbaEgzemplarzy)
                    .HasColumnName("liczba_egzemplarzy");

                entity.Property(e => e.Dostepne)
                    .HasColumnName("dostepne");

                entity.Property(e => e.Kategoria)
                    .HasColumnName("kategoria")
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(e => e.SkroconyOpis)
                    .HasColumnName("skrocony_opis")
                    .HasMaxLength(255);

                // SQLite używa TEXT zamiast VARCHAR(MAX)
                entity.Property(e => e.Opis)
                    .HasColumnName("opis")
                    .HasColumnType("TEXT");
            });

            modelBuilder.Entity<Czytelnik>(entity =>
            {
                entity.HasKey(e => e.IdCzytelnika);

                entity.Property(e => e.IdCzytelnika)
                    .HasColumnName("id_czytelnika");

                entity.Property(e => e.Imie)
                    .HasColumnName("imie")
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(e => e.Nazwisko)
                    .HasColumnName("nazwisko")
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(e => e.Email)
                    .HasColumnName("email")
                    .HasMaxLength(255)
                    .IsRequired();

                entity.HasIndex(e => e.Email)
                    .IsUnique();

                entity.Property(e => e.Telefon)
                    .HasColumnName("telefon")
                    .HasMaxLength(20);
            });

            modelBuilder.Entity<Wypozyczenie>(entity =>
            {
                entity.HasKey(e => e.IdWypozyczenia);

                entity.Property(e => e.IdWypozyczenia)
                    .HasColumnName("id_wypozyczenia");

                entity.Property(e => e.IdCzytelnika)
                    .HasColumnName("id_czytelnika");

                entity.Property(e => e.IdKsiazki)
                    .HasColumnName("id_ksiazki");

                // SQLite nie potrzebuje DATE
                entity.Property(e => e.DataWypozyczenia)
                    .HasColumnName("data_wypozyczenia");

                entity.Property(e => e.DataZwrotu)
                    .HasColumnName("data_zwrotu");

                entity.HasOne(d => d.Czytelnik)
                    .WithMany(p => p.Wypozyczenia)
                    .HasForeignKey(d => d.IdCzytelnika);

                entity.HasOne(d => d.Ksiazka)
                    .WithMany(p => p.Wypozyczenia)
                    .HasForeignKey(d => d.IdKsiazki);
            });

            modelBuilder.Entity<Administrator>(entity =>
            {
                entity.HasKey(e => e.IdAdmina);

                entity.Property(e => e.IdAdmina)
                    .HasColumnName("id_admina");

                entity.Property(e => e.Login)
                    .HasColumnName("login")
                    .HasMaxLength(50)
                    .IsRequired();

                entity.HasIndex(e => e.Login)
                    .IsUnique();

                entity.Property(e => e.Haslo)
                    .HasColumnName("haslo")
                    .HasMaxLength(255)
                    .IsRequired();
            });
        }
    }
}