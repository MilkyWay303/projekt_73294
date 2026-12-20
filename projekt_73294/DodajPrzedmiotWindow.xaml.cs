
using projekt_73294.Models;
using projekt_73294.Services;
using System.Windows;
using System.Windows.Controls;

namespace projekt_73294
{
    public partial class DodajPrzedmiotWindow : Window
    {
        private readonly MediaManagerService _manager;

        private MediaItem? _edytowanyPrzedmiot;

        public DodajPrzedmiotWindow(MediaManagerService manager)
        {
            InitializeComponent();

            _manager = manager;

            PolaFilmu.Visibility = Visibility.Visible;
            PolaMuzyki.Visibility = Visibility.Collapsed;
            PolaGry.Visibility = Visibility.Collapsed;
        }

        public DodajPrzedmiotWindow(MediaManagerService manager, MediaItem przedmiot) : this(manager)
        {
            _edytowanyPrzedmiot = przedmiot;
            Title = "Edytuj przedmiot";

            TytulTextBox.Text = przedmiot.Tytul;
            RokTextBox.Text = przedmiot.Data_Wydania.ToString();
            GatunekTextBox.Text = przedmiot.Gatunek;
            OpisTextBox.Text = przedmiot.Opis ?? "";
            FormatComboBox.SelectedIndex = przedmiot.Rodzaj == Format.Fizyczne ? 0 : 1;

            TypComboBox.IsEnabled = false;

            if (przedmiot is Film film)
            {
                TypComboBox.SelectedIndex = 0;
                RezyserTextBox.Text = film.Rezyser;
                CzasFilmuTextBox.Text = film.Czas_Trwania.ToString();
                StudioTextBox.Text = film.Studio ?? "";
            }
            else if (przedmiot is Muzyka muzyka)
            {
                TypComboBox.SelectedIndex = 1;
                WykonawcaTextBox.Text = muzyka.Wykonawca;
                CzasMuzykiTextBox.Text = muzyka.Czas_Trwania.ToString();
                AlbumTextBox.Text = muzyka.Album ?? "";
            }
            else if (przedmiot is Gra gra)
            {
                TypComboBox.SelectedIndex = 2;
                ProducentTextBox.Text = gra.Producent;
                PlatformaTextBox.Text = gra.Platforma;
            }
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
                KomunikatWindow.Pokaz("Błąd", "Uzupełnij tytuł i gatunek.", this);
                return;
            }

            if (!int.TryParse(RokTextBox.Text, out int rok))
            {
                KomunikatWindow.Pokaz("Błąd", "Podaj poprawny rok wydania.", this);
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

            if (_edytowanyPrzedmiot != null)
            {
                string staryTytul = _edytowanyPrzedmiot.Tytul;
                int staryRok = _edytowanyPrzedmiot.Data_Wydania;
                string staryGatunek = _edytowanyPrzedmiot.Gatunek;
                string? staryOpis = _edytowanyPrzedmiot.Opis;
                Format staryFormat = _edytowanyPrzedmiot.Rodzaj;

                string? staryRezyser = null, stareStudio = null;
                int staryCzasFilmu = 0;
                string? staryWykonawca = null, staryAlbum = null;
                int staryCzasMuzyki = 0;
                string? staryProducent = null, staraPlatforma = null;

                if (_edytowanyPrzedmiot is Film film)
                {
                    string rezyser = RezyserTextBox.Text.Trim();
                    string studio = StudioTextBox.Text.Trim();

                    if (string.IsNullOrWhiteSpace(rezyser) ||
                        !int.TryParse(CzasFilmuTextBox.Text.Trim(), out int czas) ||
                        czas <= 0)
                    {
                        KomunikatWindow.Pokaz("Błąd", "Podaj poprawnego reżysera i dodatni czas trwania filmu.", this);
                        return;
                    }

                    staryRezyser = film.Rezyser;
                    staryCzasFilmu = film.Czas_Trwania;
                    stareStudio = film.Studio;

                    film.Rezyser = rezyser;
                    film.Czas_Trwania = czas;
                    film.Studio = string.IsNullOrWhiteSpace(studio) ? null : studio;
                }
                else if (_edytowanyPrzedmiot is Muzyka muzyka)
                {
                    string wykonawca = WykonawcaTextBox.Text.Trim();
                    string album = AlbumTextBox.Text.Trim();

                    if (string.IsNullOrWhiteSpace(wykonawca) ||
                        !int.TryParse(CzasMuzykiTextBox.Text.Trim(), out int czas) ||
                        czas <= 0)
                    {
                        KomunikatWindow.Pokaz("Błąd", "Podaj poprawnego wykonawcę i dodatni czas trwania utworu.", this);
                        return;
                    }

                    staryWykonawca = muzyka.Wykonawca;
                    staryCzasMuzyki = muzyka.Czas_Trwania;
                    staryAlbum = muzyka.Album;

                    muzyka.Wykonawca = wykonawca;
                    muzyka.Czas_Trwania = czas;
                    muzyka.Album = string.IsNullOrWhiteSpace(album) ? null : album;
                }
                else if (_edytowanyPrzedmiot is Gra gra)
                {
                    string producent = ProducentTextBox.Text.Trim();
                    string platforma = PlatformaTextBox.Text.Trim();

                    if (string.IsNullOrWhiteSpace(producent) ||
                        string.IsNullOrWhiteSpace(platforma))
                    {
                        KomunikatWindow.Pokaz("Błąd", "Uzupełnij producenta i platformę gry.", this);
                        return;
                    }

                    staryProducent = gra.Producent;
                    staraPlatforma = gra.Platforma;

                    gra.Producent = producent;
                    gra.Platforma = platforma;
                }

                _edytowanyPrzedmiot.Tytul = tytul;
                _edytowanyPrzedmiot.Data_Wydania = rok;
                _edytowanyPrzedmiot.Gatunek = gatunek;
                _edytowanyPrzedmiot.Opis = string.IsNullOrWhiteSpace(opis) ? null : opis;
                _edytowanyPrzedmiot.Rodzaj = format;

                if (_manager.Edytuj_Przedmiot(_edytowanyPrzedmiot))
                {
                    KomunikatWindow.Pokaz("Sukces", "Przedmiot został zaktualizowany.", this);
                    DialogResult = true;
                    Close();
                }
                else
                {
                    _edytowanyPrzedmiot.Tytul = staryTytul;
                    _edytowanyPrzedmiot.Data_Wydania = staryRok;
                    _edytowanyPrzedmiot.Gatunek = staryGatunek;
                    _edytowanyPrzedmiot.Opis = staryOpis;
                    _edytowanyPrzedmiot.Rodzaj = staryFormat;

                    if (_edytowanyPrzedmiot is Film staryFilm)
                    {
                        staryFilm.Rezyser = staryRezyser!;
                        staryFilm.Czas_Trwania = staryCzasFilmu;
                        staryFilm.Studio = stareStudio;
                    }
                    else if (_edytowanyPrzedmiot is Muzyka staraMuzyka)
                    {
                        staraMuzyka.Wykonawca = staryWykonawca!;
                        staraMuzyka.Czas_Trwania = staryCzasMuzyki;
                        staraMuzyka.Album = staryAlbum;
                    }
                    else if (_edytowanyPrzedmiot is Gra staraGra)
                    {
                        staraGra.Producent = staryProducent!;
                        staraGra.Platforma = staraPlatforma!;
                    }

                    KomunikatWindow.Pokaz("Błąd", "Nie udało się zapisać zmian w bazie danych.", this);
                }

                return;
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
                    KomunikatWindow.Pokaz("Błąd", "Podaj poprawnego reżysera i czas trwania filmu.", this);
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
                    KomunikatWindow.Pokaz("Błąd", "Podaj poprawnego wykonawcę i czas trwania utworu.", this);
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
                    KomunikatWindow.Pokaz("Błąd", "Uzupełnij producenta i platformę gry.", this);
                    return;
                }

                przedmiot = new Gra(
                    tytul, rok, gatunek, opis, format,
                    producent, platforma);
            }

            if (_manager.Dodaj_Przedmiot(przedmiot))
            {
                KomunikatWindow.Pokaz("Sukces", "Przedmiot został dodany.", this);
                DialogResult = true;
                Close();
            }
            else
            {
                KomunikatWindow.Pokaz("Błąd", "Nie udało się dodać przedmiotu. Możliwy duplikat.", this);
            }
        }

    }
}
