using System.Linq;
using System.Windows;
using Biblioteka.Data;
using Biblioteka.Models;

namespace Biblioteka
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            using (var db = new BibliotekaContext())
            {
                db.Database.EnsureCreated();

                if (!db.Administratorzy.Any())
                {
                    db.Administratorzy.Add(new Administrator
                    {
                        Login = "admin",
                        Haslo = "admin123"
                    });
                }

                if (!db.Ksiazki.Any())
                {
                    db.Ksiazki.Add(new Ksiazka
                    {
                        Tytul = "Hobbit",
                        Autor = "J.R.R. Tolkien",
                        RokWydania = 1937,
                        Isbn = "123456789",
                        LiczbaEgzemplarzy = 5,
                        Dostepne = 5,
                        Kategoria = "Fantasy",
                        SkroconyOpis = "Klasyczna powieść fantasy",
                        Opis = "Przygody Bilbo Bagginsa"
                    });
                }

                db.SaveChanges();
            }

            base.OnStartup(e);
        }
    }
}