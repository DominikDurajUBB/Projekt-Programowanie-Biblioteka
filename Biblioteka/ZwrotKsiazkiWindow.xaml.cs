using System;
using System.Windows;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Biblioteka.Data;
using Biblioteka.Models;

namespace Biblioteka
{
    public partial class ZwrotKsiazkiWindow : Window
    {
        public ZwrotKsiazkiWindow()
        {
            InitializeComponent();
            ZaladujWypozyczoneKsiazki();
        }

        private void ZaladujWypozyczoneKsiazki()
        {
            try
            {
                using (var context = new BibliotekaContext())
                {
                   
                    var aktywneWypozyczenia = context.Wypozyczenia
                        .Include(w => w.Czytelnik)
                        .Include(w => w.Ksiazka)
                        .Where(w => w.DataZwrotu == null)
                        .ToList()
                        .Select(w => new
                        {
                            IdWypozyczenia = w.IdWypozyczenia,
                            OpisWypozyczenia = $"{w.Czytelnik.Imie} {w.Czytelnik.Nazwisko} -> \"{w.Ksiazka.Tytul}\" (od: {w.DataWypozyczenia:dd.MM.yyyy})"
                        })
                        .ToList();

                    CmbWypozyczone.ItemsSource = aktywneWypozyczenia;
                    CmbWypozyczone.SelectedValuePath = "IdWypozyczenia";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Błąd ładowania danych: {ex.Message}", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ZatwierdzZwrot_Click(object sender, RoutedEventArgs e)
        {
            if (CmbWypozyczone.SelectedValue == null)
            {
                MessageBox.Show("Wybierz z listy pozycję, którą chcesz zwrócić!", "Uwaga", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int idWypozyczenia = (int)CmbWypozyczone.SelectedValue;

            try
            {
                using (var context = new BibliotekaContext())
                {
                    var wypozyczenie = context.Wypozyczenia.Find(idWypozyczenia);

                    if (wypozyczenie != null)
                    {
                        wypozyczenie.DataZwrotu = DateTime.Now;

                      
                        var ksiazka = context.Ksiazki.Find(wypozyczenie.IdKsiazki);
                        if (ksiazka != null)
                        {
                            ksiazka.Dostepne++;
                        }

                     
                        context.SaveChanges();

                        MessageBox.Show("Książka została pomyślnie zwrócona do biblioteki!", "Sukces", MessageBoxButton.OK, MessageBoxImage.Information);
                        this.DialogResult = true;
                        this.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                
                string szczegoly = ex.InnerException != null ? ex.InnerException.Message : "Brak dodatkowych szczegółów";

               
                if (ex.InnerException?.InnerException != null)
                {
                    szczegoly += "\n\n" + ex.InnerException.InnerException.Message;
                }

                MessageBox.Show($"Błąd: {ex.Message}\n\nKomunikat SQL: {szczegoly}", "Szczegółowy błąd SQL", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        
    }

    }

