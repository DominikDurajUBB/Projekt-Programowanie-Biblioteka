using System;
using System.Windows;
using System.Linq;
using Biblioteka.Data;
using Biblioteka.Models;

namespace Biblioteka
{
    public partial class WypozyczKsiazkeWindow : Window
    {
        public WypozyczKsiazkeWindow()
        {
            InitializeComponent();
            ZaladujDaneDoMenu();
        }

        private void ZaladujDaneDoMenu()
        {
            try
            {
                using (var context = new BibliotekaContext())
                {
                   
                    var czytelnicy = context.Czytelnicy
                        .ToList()
                        .Select(c => new {
                            IdCzytelnika = c.IdCzytelnika,
                            PelneNazwisko = $"{c.Imie} {c.Nazwisko} (ID: {c.IdCzytelnika})"
                        }).ToList();

                    CmbCzytelnicy.ItemsSource = czytelnicy;
                    CmbCzytelnicy.SelectedValuePath = "IdCzytelnika";

                   
                    var ksiazki = context.Ksiazki
                        .Where(k => k.Dostepne > 0)
                        .ToList()
                        .Select(k => new {
                            IdKsiazki = k.IdKsiazki,
                            PelnyTytul = $"\"{k.Tytul}\" - {k.Autor} (Dostępne: {k.Dostepne})"
                        }).ToList();

                    CmbKsiazki.ItemsSource = ksiazki;
                    CmbKsiazki.SelectedValuePath = "IdKsiazki";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Błąd podczas ładowania list: {ex.Message}", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Wypozycz_Click(object sender, RoutedEventArgs e)
        {
           
            if (CmbCzytelnicy.SelectedValue == null || CmbKsiazki.SelectedValue == null)
            {
                MessageBox.Show("Musisz wybrać zarówno czytelnika, jak i książkę!", "Uwaga", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int idCzytelnika = (int)CmbCzytelnicy.SelectedValue;
            int idKsiazki = (int)CmbKsiazki.SelectedValue;

            try
            {
                using (var context = new BibliotekaContext())
                {
                   
                    var ksiazka = context.Ksiazki.Find(idKsiazki);

                    if (ksiazka == null || ksiazka.Dostepne <= 0)
                    {
                        MessageBox.Show("Niestety, ta książka nie jest już dostępna.", "Brak egzemplarzy", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

              
                    var noweWypozyczenie = new Wypozyczenie
                    {
                        IdCzytelnika = idCzytelnika,
                        IdKsiazki = idKsiazki,
                        DataWypozyczenia = DateTime.Now, 
                        DataZwrotu = null 
                    };

                    ksiazka.Dostepne--;

             
                    context.Wypozyczenia.Add(noweWypozyczenie);
                    context.SaveChanges();
                }

                MessageBox.Show("Książka została pomyślnie wypożyczona czytelnikowi!", "Sukces", MessageBoxButton.OK, MessageBoxImage.Information);
                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Wystąpił błąd podczas rejestracji wypożyczenia: {ex.InnerException?.Message ?? ex.Message}", "Błąd SQL", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}