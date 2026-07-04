using System;
using System.Windows;
using Biblioteka.Data;
using Biblioteka.Models;

namespace Biblioteka
{
    public partial class DodajCzytelnikaWindow : Window
    {
        public DodajCzytelnikaWindow()
        {
            InitializeComponent();
        }

        private void Zapisz_Click(object sender, RoutedEventArgs e)
        {
            
            if (string.IsNullOrWhiteSpace(TxtImie.Text) || string.IsNullOrWhiteSpace(TxtNazwisko.Text) || string.IsNullOrWhiteSpace(TxtEmail.Text))
            {
                MessageBox.Show("Pola Imię, Nazwisko oraz Email są obowiązkowe!", "Ostrzeżenie", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (var context = new BibliotekaContext())
                {
                    var nowyCzytelnik = new Czytelnik
                    {
                        Imie = TxtImie.Text,
                        Nazwisko = TxtNazwisko.Text,
                        Email = TxtEmail.Text,
                      
                        Telefon = string.IsNullOrWhiteSpace(TxtTelefon.Text) ? null : TxtTelefon.Text
                    };

                    context.Czytelnicy.Add(nowyCzytelnik);
                    context.SaveChanges();
                }

                MessageBox.Show("Czytelnik został pomyślnie zarejestrowany!", "Sukces", MessageBoxButton.OK, MessageBoxImage.Information);
                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Błąd podczas zapisu: {ex.InnerException?.Message ?? ex.Message}", "Błąd bazy danych", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}