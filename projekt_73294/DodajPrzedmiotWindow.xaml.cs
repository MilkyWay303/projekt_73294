
using projekt_73294.Models;
using projekt_73294.Services;
using System.Windows;
using System.Windows.Controls;

namespace projekt_73294
{
    public partial class DodajPrzedmiotWindow : Window
    {
        private readonly MediaManagerService _manager;

        public DodajPrzedmiotWindow(MediaManagerService manager)
        {
            InitializeComponent();

            _manager = manager;

            PolaFilmu.Visibility = Visibility.Visible;
            PolaMuzyki.Visibility = Visibility.Collapsed;
            PolaGry.Visibility = Visibility.Collapsed;
        }

        private void TypComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (PolaFilmu == null || PolaMuzyki == null || PolaGry == null)
            {
                return;
            }

            string? wybrany_typ = ((ComboBoxItem)TypComboBox.SelectedItem).Content.ToString();

            PolaFilmu.Visibility = Visibility.Collapsed;
            PolaMuzyki.Visibility = Visibility.Collapsed;
            PolaGry.Visibility = Visibility.Collapsed;

            if (wybrany_typ == "Film")
            {
                PolaFilmu.Visibility = Visibility.Visible;
            }
            else if (wybrany_typ == "Muzyka")
            {
                PolaMuzyki.Visibility = Visibility.Visible;
            }
            else if (wybrany_typ == "Gra")
            {
                PolaGry.Visibility = Visibility.Visible;
            }
        }

        private void Anuluj_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }


        private void Dodaj_Click(object sender, RoutedEventArgs e)
        {
            string tytul = TytulTextBox.Text.Trim();
            string gatunek = GatunekTextBox.Text.Trim();
            string opis = OpisTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(tytul) ||
                string.IsNullOrWhiteSpace(gatunek))
            {
                MessageBox.Show("Uzupełnij tytuł i gatunek.");
                return;
            }

            if (!int.TryParse(RokTextBox.Text, out int rok))
            {
                MessageBox.Show("Podaj poprawny rok wydania.");
                return;
            }

            Format format;

            if (((ComboBoxItem)FormatComboBox.SelectedItem).Content.ToString() == "Fizyczne")
            {
                format = Format.Fizyczne;
            }
            else
            {
                format = Format.Cyfrowe;
            }

            string? typ = ((ComboBoxItem)TypComboBox.SelectedItem).Content.ToString();

            MediaItem przedmiot;

            if (typ == "Film")
            {
                string rezyser = RezyserTextBox.Text.Trim();
                string studio = StudioTextBox.Text.Trim();

                if (string.IsNullOrWhiteSpace(rezyser) ||
                    !int.TryParse(CzasFilmuTextBox.Text, out int czas))
                {
                    MessageBox.Show("Podaj poprawnego reżysera i czas trwania filmu.");
                    return;
                }

                przedmiot = new Film(
                    tytul, rok, gatunek, opis, format,
                    rezyser, czas,
                    string.IsNullOrWhiteSpace(studio) ? null : studio);
            }
            else if (typ == "Muzyka")
            {
                string wykonawca = WykonawcaTextBox.Text.Trim();
                string album = AlbumTextBox.Text.Trim();

                if (string.IsNullOrWhiteSpace(wykonawca) ||
                    !int.TryParse(CzasMuzykiTextBox.Text, out int czas))
                {
                    MessageBox.Show("Podaj poprawnego wykonawcę i czas trwania utworu.");
                    return;
                }

                przedmiot = new Muzyka(
                    tytul, rok, gatunek, opis, format,
                    wykonawca, czas,
                    string.IsNullOrWhiteSpace(album) ? null : album);
            }
            else
            {
                string producent = ProducentTextBox.Text.Trim();
                string platforma = PlatformaTextBox.Text.Trim();

                if (string.IsNullOrWhiteSpace(producent) ||
                    string.IsNullOrWhiteSpace(platforma))
                {
                    MessageBox.Show("Uzupełnij producenta i platformę gry.");
                    return;
                }

                przedmiot = new Gra(
                    tytul, rok, gatunek, opis, format,
                    producent, platforma);
            }

            if (_manager.Dodaj_Przedmiot(przedmiot))
            {
                MessageBox.Show("Przedmiot został dodany.");
                DialogResult = true;
                Close();
            }
            else
            {
                MessageBox.Show("Nie udało się dodać przedmiotu. Możliwy duplikat.");
            }
        }

    }
}
