using System;
using System.Windows;
using Biblioteka.Data;
using Biblioteka.Models;

namespace Biblioteka
{
    public partial class DodajKsiazkuWindow : Window
    {
        public DodajKsiazkuWindow()
        {
            InitializeComponent();
        }

        private void Zapisz_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtTytul.Text) || string.IsNullOrWhiteSpace(TxtAutor.Text) || string.IsNullOrWhiteSpace(TxtKategoria.Text))
            {
                MessageBox.Show("Pola Tytuł, Autor i Kategoria są obowiązkowe!", "Ostrzeżenie", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int.TryParse(TxtRokWydania.Text, out int rok);
            int.TryParse(TxtLiczba.Text, out int liczbaEgz);

            try
            {
                var nowaKsiazka = new Ksiazka
                {
                    Tytul = TxtTytul.Text,
                    Autor = TxtAutor.Text,
                    Kategoria = TxtKategoria.Text,
                    RokWydania = rok,
                    Isbn = string.IsNullOrWhiteSpace(TxtIsbn.Text) ? null : TxtIsbn.Text,
                    LiczbaEgzemplarzy = liczbaEgz,
                    Dostepne = liczbaEgz,
                    SkroconyOpis = string.IsNullOrWhiteSpace(TxtSkroconyOpis.Text) ? null : TxtSkroconyOpis.Text,
                    Opis = string.IsNullOrWhiteSpace(TxtOpis.Text) ? null : TxtOpis.Text
                };

                using (var context = new BibliotekaContext())
                {
                    context.Ksiazki.Add(nowaKsiazka);
                    context.SaveChanges();
                }

                MessageBox.Show("Książka została pomyślnie dodana!", "Sukces", MessageBoxButton.OK, MessageBoxImage.Information);
                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Błąd: {ex.Message}", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}