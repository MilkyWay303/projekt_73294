
using projekt_73294.Models;
using projekt_73294.Services;
using System.Windows;
using System.Linq;

namespace projekt_73294
{
    public partial class DodajZnajomegoWindow : Window
    {
        private readonly MediaManagerService _manager;

        private Znajomy? _edytowanyZnajomy;

        public DodajZnajomegoWindow(MediaManagerService manager)
        {
            InitializeComponent();
            _manager = manager;
        }

        public DodajZnajomegoWindow(MediaManagerService manager, Znajomy znajomy) : this(manager)
        {
            _edytowanyZnajomy = znajomy;
            Title = "Edytuj znajomego";

            ImieTextBox.Text = znajomy.Imie;
            NazwiskoTextBox.Text = znajomy.Nazwisko;
            TelefonTextBox.Text = znajomy.Telefon;
            EmailTextBox.Text = znajomy.Email;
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
                KomunikatWindow.Pokaz("Błąd", "Uzupełnij imię i nazwisko.", this);
                return;
            }

            if (!string.IsNullOrWhiteSpace(telefon))
            {
                if (telefon.Length != 9 || !telefon.All(char.IsDigit))
                {
                    KomunikatWindow.Pokaz("Błąd", "Numer telefonu musi zawierać dokładnie 9 cyfr.", this);
                    return;
                }
            }

            if (_edytowanyZnajomy != null)
            {
                string stareImie = _edytowanyZnajomy.Imie;
                string stareNazwisko = _edytowanyZnajomy.Nazwisko;
                string? staryTelefon = _edytowanyZnajomy.Telefon;
                string? staryEmail = _edytowanyZnajomy.Email;

                _edytowanyZnajomy.Imie = imie;
                _edytowanyZnajomy.Nazwisko = nazwisko;
                _edytowanyZnajomy.Telefon = string.IsNullOrWhiteSpace(telefon) ? null : telefon;
                _edytowanyZnajomy.Email = string.IsNullOrWhiteSpace(email) ? null : email;

                if (_manager.Edytuj_Znajomego(_edytowanyZnajomy))
                {
                    KomunikatWindow.Pokaz("Sukces", "Dane znajomego zostały zaktualizowane.", this);
                    DialogResult = true;
                    Close();
                }
                else
                {
                    _edytowanyZnajomy.Imie = stareImie;
                    _edytowanyZnajomy.Nazwisko = stareNazwisko;
                    _edytowanyZnajomy.Telefon = staryTelefon;
                    _edytowanyZnajomy.Email = staryEmail;

                    KomunikatWindow.Pokaz("Błąd", "Nie udało się zapisać zmian w bazie danych.", this);
                }
            }
            else
            {
                Znajomy znajomy = new Znajomy(
                    imie,
                    nazwisko,
                    string.IsNullOrWhiteSpace(telefon) ? null : telefon,
                    string.IsNullOrWhiteSpace(email) ? null : email
                );

                if (_manager.Dodaj_Znajomego(znajomy))
                {
                    KomunikatWindow.Pokaz("Sukces", "Znajomy został dodany.", this);
                    DialogResult = true;
                    Close();
                }
                else
                {
                    KomunikatWindow.Pokaz("Błąd", "Ten znajomy już istnieje.", this);
                }
            }
        }
    }
}
