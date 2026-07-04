using System.Windows;

namespace Biblioteka
{
    public partial class LoginWindow : Window
    {
        public string ZalogowanaRola { get; private set; } = "";

        public LoginWindow()
        {
            InitializeComponent();
        }

        private void Zaloguj_Click(object sender, RoutedEventArgs e)
        {
            string wpisanyTekst = TxtRola.Text.Trim().ToUpper();

            if (wpisanyTekst == "ADMIN" || wpisanyTekst == "CZYTELNIK")
            {
                ZalogowanaRola = wpisanyTekst;
                DialogResult = true;
            }
            else
            {
                MessageBox.Show("Niepoprawna rola!");
            }
        }
    }
}