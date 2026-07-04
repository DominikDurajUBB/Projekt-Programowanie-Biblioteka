using System;
using System.Collections.Generic;

namespace Biblioteka.Models
{
    public class Ksiazka
    {
        public int IdKsiazki { get; set; }
        public string Tytul { get; set; } = string.Empty;
        public string Autor { get; set; } = string.Empty;
        public int RokWydania { get; set; }
        public string? Isbn { get; set; }
        public int LiczbaEgzemplarzy { get; set; }
        public int Dostepne { get; set; }
        public string Kategoria { get; set; } = string.Empty;
        public string? SkroconyOpis { get; set; }
        public string? Opis { get; set; }

        public virtual ICollection<Wypozyczenie> Wypozyczenia { get; set; } = new List<Wypozyczenie>();
    }

    public class Czytelnik
    {
        public int IdCzytelnika { get; set; }
        public string Imie { get; set; } = string.Empty;
        public string Nazwisko { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Telefon { get; set; }

        public virtual ICollection<Wypozyczenie> Wypozyczenia { get; set; } = new List<Wypozyczenie>();
    }

    public class Wypozyczenie
    {
        public int IdWypozyczenia { get; set; }
        public int IdCzytelnika { get; set; }
        public int IdKsiazki { get; set; }
        public DateTime DataWypozyczenia { get; set; }
        public DateTime? DataZwrotu { get; set; }

        public virtual Czytelnik Czytelnik { get; set; } = null!;
        public virtual Ksiazka Ksiazka { get; set; } = null!;
    }

    public class Administrator
    {
        public int IdAdmina { get; set; }
        public string Login { get; set; } = string.Empty;
        public string Haslo { get; set; } = string.Empty;
    }
}