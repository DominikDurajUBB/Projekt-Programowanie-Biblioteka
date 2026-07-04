using System.Collections.ObjectModel;
using System.Linq;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Biblioteka.Data;
using Biblioteka.Models;

namespace Biblioteka.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly BibliotekaContext _context;
        private ObservableCollection<Ksiazka> _ksiazki;

        public ObservableCollection<Ksiazka> Ksiazki
        {
            get => _ksiazki;
            set { _ksiazki = value; OnPropertyChanged(); }
        }

        public MainViewModel()
        {
            _context = new BibliotekaContext();
            WczytajDane();
        }

        public void WczytajDane()
        {
            try
            {
                
                var listaKsiazek = _context.Ksiazki.ToList();
                Ksiazki = new ObservableCollection<Ksiazka>(listaKsiazek);
            }
            catch
            {
                
                Ksiazki = new ObservableCollection<Ksiazka>();
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}