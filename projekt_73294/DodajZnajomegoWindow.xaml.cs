
using projekt_73294.Models;
using projekt_73294.Services;
using System.Windows;
using System.Linq;

namespace projekt_73294
{
    public partial class DodajZnajomegoWindow : Window
    {
        private readonly MediaManagerService _manager;

        public DodajZnajomegoWindow(MediaManagerService manager)
        {
            InitializeComponent();
            _manager = manager;
        }

        private void Anuluj_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void Dodaj_Click(object sender, RoutedEventArgs e)
        {
            string imie = ImieTextBox.Text.Trim();
            string nazwisko = NazwiskoTextBox.Text.Trim();
            string telefon = TelefonTextBox.Text.Trim();
            string email = EmailTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(imie) ||
                string.IsNullOrWhiteSpace(nazwisko))
            {
                MessageBox.Show("Uzupełnij imię i nazwisko.");
                return;
            }

            if (!string.IsNullOrWhiteSpace(telefon))
            {
                if (telefon.Length != 9 || !telefon.All(char.IsDigit))
                {
                    MessageBox.Show("Numer telefonu musi zawierać dokładnie 9 cyfr.");
                    return;
                }
            }

            Znajomy znajomy = new Znajomy(
                imie,
                nazwisko,
                string.IsNullOrWhiteSpace(telefon) ? null : telefon,
                string.IsNullOrWhiteSpace(email) ? null : email
            );

            if (_manager.Dodaj_Znajomego(znajomy))
            {
                MessageBox.Show("Znajomy został dodany.");
                DialogResult = true;
                Close();
            }
            else
            {
                MessageBox.Show("Ten znajomy już istnieje.");
            }
        }
    }
}
