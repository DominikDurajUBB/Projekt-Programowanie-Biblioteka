using System;
using System.Windows;
using System.Linq;
using Biblioteka.Data;
using Biblioteka.Models;
using Microsoft.EntityFrameworkCore;

namespace Biblioteka
{
    public partial class MainWindow : Window
    {
        private string rola = "";

        public MainWindow()
        {
            InitializeComponent();

            LoginWindow login = new LoginWindow();
            bool? wynik = login.ShowDialog();

            if (wynik == true)
            {
                rola = login.ZalogowanaRola;

                if (rola == "ADMIN")
                    this.Title = "Panel Administratora";
                else
                    this.Title = "Panel Czytelnika";

                WczytajKsiazki();
            }
            else
            {
                Application.Current.Shutdown();
            }
        }
        private void WczytajKsiazki()
        {
            try
            {
                using (var context = new BibliotekaContext())
                {
                    var listaKsiazek = context.Ksiazki.ToList();
                    DaneGrid.ItemsSource = listaKsiazek;
                }
            }
            catch
            {
                MessageBox.Show("Nie udało się połączyć z bazą danych w celu pobrania książek.", "Błąd połączenia", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void WczytajCzytelnikow()
        {
            try
            {
                using (var context = new BibliotekaContext())
                {
                    var czytelnicyZBase = context.Czytelnicy
                        .Include(c => c.Wypozyczenia)
                        .ThenInclude(w => w.Ksiazka)
                        .ToList();

                    var listaDoTabeli = czytelnicyZBase.Select(c => new
                    {
                        IdCzytelnika = c.IdCzytelnika,
                        Imie = c.Imie,
                        Nazwisko = c.Nazwisko,
                        Email = c.Email,
                        Telefon = c.Telefon,
                        Wypozyczenia = string.Join(", ", c.Wypozyczenia
                            .Where(w => w.DataZwrotu == null && w.Ksiazka != null)
                            .Select(w => $"\"{w.Ksiazka.Tytul}\""))
                    }).ToList();

                    DaneGrid.ItemsSource = listaDoTabeli;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Nie udało się pobrać listy czytelników: {ex.Message}", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void PokazKsiazki_Click(object sender, RoutedEventArgs e)
        {
            WczytajKsiazki();
        }

        private void PokazCzytelnicy_Click(object sender, RoutedEventArgs e)
        {
            WczytajCzytelnikow();
        }

        private void DodajEgzemplarz_Click(object sender, RoutedEventArgs e)
        {
            if (rola == "CZYTELNIK")
            {
                MessageBox.Show("Brak uprawnień!");
                return;
            }

            if (DaneGrid.SelectedItem is Ksiazka zaznaczonaKsiazka)
            {
                try
                {
                    using (var context = new BibliotekaContext())
                    {
                        var ksiazkaZ_Bazy = context.Ksiazki.Find(zaznaczonaKsiazka.IdKsiazki);
                        if (ksiazkaZ_Bazy != null)
                        {
                            ksiazkaZ_Bazy.LiczbaEgzemplarzy++;
                            ksiazkaZ_Bazy.Dostepne++;
                            context.SaveChanges();
                            WczytajKsiazki();
                            MessageBox.Show($"Dodano egzemplarz książki '{ksiazkaZ_Bazy.Tytul}'.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Błąd: {ex.Message}");
                }
            }
        }

        private void UsuńEgzemplarz_Click(object sender, RoutedEventArgs e)
        {
            if (rola == "CZYTELNIK")
            {
                MessageBox.Show("Brak uprawnień!");
                return;
            }

            if (DaneGrid.SelectedItem is Ksiazka zaznaczonaKsiazka)
            {
                try
                {
                    using (var context = new BibliotekaContext())
                    {
                        var ksiazkaZ_Bazy = context.Ksiazki.Find(zaznaczonaKsiazka.IdKsiazki);
                        if (ksiazkaZ_Bazy != null && ksiazkaZ_Bazy.LiczbaEgzemplarzy > 0)
                        {
                            ksiazkaZ_Bazy.LiczbaEgzemplarzy--;
                            if (ksiazkaZ_Bazy.Dostepne > 0)
                                ksiazkaZ_Bazy.Dostepne--;

                            context.SaveChanges();
                            WczytajKsiazki();
                            MessageBox.Show("Usunięto egzemplarz.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Błąd: {ex.Message}");
                }
            }
        }

        private void UsunCalkowicie_Click(object sender, RoutedEventArgs e)
        {
            if (rola == "CZYTELNIK")
            {
                MessageBox.Show("Brak uprawnień!");
                return;
            }

            if (DaneGrid.SelectedItem is Ksiazka zaznaczonaKsiazka)
            {
                var wynik = MessageBox.Show(
                    $"Czy usunąć książkę '{zaznaczonaKsiazka.Tytul}'?",
                    "Potwierdzenie",
                    MessageBoxButton.YesNo);

                if (wynik == MessageBoxResult.Yes)
                {
                    try
                    {
                        using (var context = new BibliotekaContext())
                        {
                            var ksiazka = context.Ksiazki.Find(zaznaczonaKsiazka.IdKsiazki);
                            if (ksiazka != null)
                            {
                                context.Ksiazki.Remove(ksiazka);
                                context.SaveChanges();
                                WczytajKsiazki();
                            }
                        }
                    }
                    catch
                    {
                        MessageBox.Show("Nie można usunąć książki.");
                    }
                }
            }
        }

        private void UsunCzytelnika_Click(object sender, RoutedEventArgs e)
        {
            if (rola == "CZYTELNIK")
            {
                MessageBox.Show("Brak uprawnień!");
                return;
            }

            MessageBox.Show("Usuwanie czytelnika działa tylko dla administratora.");
        }

        private void DodajCzytelnika_Click(object sender, RoutedEventArgs e)
        {
            if (rola == "CZYTELNIK")
            {
                MessageBox.Show("Brak uprawnień!");
                return;
            }

            DodajCzytelnikaWindow okno = new DodajCzytelnikaWindow();
            okno.Owner = this;

            if (okno.ShowDialog() == true)
            {
                WczytajCzytelnikow();
            }
        }

        private void DodajKsiazke_Click(object sender, RoutedEventArgs e)
        {
            if (rola == "CZYTELNIK")
            {
                MessageBox.Show("Brak uprawnień!");
                return;
            }

            DodajKsiazkuWindow okno = new DodajKsiazkuWindow();
            okno.Owner = this;

            if (okno.ShowDialog() == true)
            {
                WczytajKsiazki();
            }
        }

        private void WypozyczKsiazke_Click(object sender, RoutedEventArgs e)
        {
            WypozyczKsiazkeWindow okno = new WypozyczKsiazkeWindow();
            okno.Owner = this;

            if (okno.ShowDialog() == true)
            {
                WczytajKsiazki();
            }
        }

        private void WczytajWypozyczenia()
        {
            try
            {
                using (var context = new BibliotekaContext())
                {
                    var lista = context.Wypozyczenia
                        .Include(w => w.Ksiazka)
                        .Include(w => w.Czytelnik)
                        .ToList();

                    var wynik = lista.Select(w => new
                    {
                        Id = w.IdWypozyczenia,
                        Czytelnik = w.Czytelnik.Imie + " " + w.Czytelnik.Nazwisko,
                        Ksiazka = w.Ksiazka.Tytul,
                        DataWypozyczenia = w.DataWypozyczenia.ToString("yyyy-MM-dd"),
                        DataZwrotu = w.DataZwrotu.HasValue
                            ? w.DataZwrotu.Value.ToString("yyyy-MM-dd")
                            : "Brak",
                        Status = w.DataZwrotu == null ? "Wypożyczona" : "Zwrócona"
                    }).ToList();

                    DaneGrid.ItemsSource = wynik;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Błąd: {ex.Message}");
            }
        }

        private void PokazWypozyczenia_Click(object sender, RoutedEventArgs e)
        {
            WczytajWypozyczenia();
        }

        private void ZwrotKsiazki_Click(object sender, RoutedEventArgs e)
        {
            ZwrotKsiazkiWindow okno = new ZwrotKsiazkiWindow();
            okno.Owner = this;

            if (okno.ShowDialog() == true)
            {
                WczytajKsiazki();
            }
        }
    }
}