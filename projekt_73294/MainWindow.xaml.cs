using projekt_73294.Models;
using projekt_73294.Services;
using System.Diagnostics;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
//using System.Windows.Controls;
using System.Linq;
using System.Collections.Generic;
using System;

namespace projekt_73294
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly DatabaseManager _baza;
        private readonly MediaCollection _kolekcja;
        private readonly MediaManagerService _manager;

        public MainWindow()
        {

            InitializeComponent();

            _baza = new DatabaseManager();
            _baza.Utworz_Tabele();

            _kolekcja = new MediaCollection();
            _manager = new MediaManagerService(_kolekcja, _baza);

            _manager.Wczytaj_Dane();

            TabelaKolekcji.ItemsSource = _kolekcja.Lista_Przedmiotow;

            LiczbaPrzedmiotow.Text = _kolekcja.Lista_Przedmiotow.Count.ToString();

            LiczbaFilmow.Text = _kolekcja.Lista_Przedmiotow
                .Count(item => item is Film).ToString();

            LiczbaWypozyczen.Text = _manager.Lista_Wypozyczen
                .Count(item => !item.Czy_Zwrocone).ToString();




        }

        private void PrzyciskDodaj_Click(object sender, RoutedEventArgs e)
        {
            DodajPrzedmiotWindow okno = new DodajPrzedmiotWindow(_manager);
            okno.Owner = this;

            if (okno.ShowDialog() == true)
            {
                TabelaKolekcji.ItemsSource = null;
                Filtruj_Kolekcje();

                LiczbaPrzedmiotow.Text = _kolekcja.Lista_Przedmiotow.Count.ToString();

                LiczbaFilmow.Text = _kolekcja.Lista_Przedmiotow
                    .Count(item => item is Film).ToString();
            }
        }


        private void Filtruj_Kolekcje()
        {
            if (_kolekcja == null ||
                FiltrTypuComboBox.SelectedItem == null)
            {
                return;
            }

            string szukany_tytul = WyszukiwarkaTextBox.Text.Trim();

            string? wybrany_typ = ((ComboBoxItem)FiltrTypuComboBox.SelectedItem).Content.ToString();

            IEnumerable<MediaItem> wyniki = _kolekcja.Lista_Przedmiotow;

            if (!string.IsNullOrWhiteSpace(szukany_tytul))
            {
                wyniki = wyniki.Where(item =>
                    item.Tytul.Contains(szukany_tytul, StringComparison.OrdinalIgnoreCase));
            }

            if (wybrany_typ == "Film")
            {
                wyniki = wyniki.Where(item => item is Film);
            }
            else if (wybrany_typ == "Muzyka")
            {
                wyniki = wyniki.Where(item => item is Muzyka);
            }
            else if (wybrany_typ == "Gra")
            {
                wyniki = wyniki.Where(item => item is Gra);
            }

            TabelaKolekcji.ItemsSource = wyniki.ToList();
        }

        private void WyszukiwarkaTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            Filtruj_Kolekcje();
        }

        private void FiltrTypuComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (FiltrTypuComboBox.SelectedItem == null)
            {
                return;
            }

            Filtruj_Kolekcje();
        }


        private void TabelaKolekcji_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (TabelaKolekcji.SelectedItem is not MediaItem przedmiot)
            {
                PanelSzczegolow.Visibility = Visibility.Collapsed;
                BrakWyboruText.Visibility = Visibility.Visible;
                return;
            }

            BrakWyboruText.Visibility = Visibility.Collapsed;
            PanelSzczegolow.Visibility = Visibility.Visible;

            SzczegolyTytul.Text = przedmiot.Tytul;
            SzczegolyRok.Text = przedmiot.Data_Wydania.ToString();
            SzczegolyGatunek.Text = przedmiot.Gatunek;
            SzczegolyFormat.Text = przedmiot.Rodzaj.ToString();
            SzczegolyOpis.Text = string.IsNullOrWhiteSpace(przedmiot.Opis)
                ? "Brak opisu"
                : przedmiot.Opis;

            DodatkoweSzczegoly.Children.Clear();

            void Dodaj_Szczegol(string nazwa, string wartosc)
            {
                TextBlock etykieta = new TextBlock
                {
                    Text = nazwa,
                    Foreground = System.Windows.Media.Brushes.Gray,
                    FontSize = 10
                };

                TextBlock tekst = new TextBlock
                {
                    Text = wartosc,
                    Foreground = System.Windows.Media.Brushes.White,
                    FontSize = 13,
                    Margin = new Thickness(0, 5, 0, 15),
                    TextWrapping = TextWrapping.Wrap
                };

                DodatkoweSzczegoly.Children.Add(etykieta);
                DodatkoweSzczegoly.Children.Add(tekst);
            }

            if (przedmiot is Film film)
            {
                Dodaj_Szczegol("REŻYSER", film.Rezyser);
                Dodaj_Szczegol("CZAS TRWANIA", film.Czas_Trwania + " min");
                Dodaj_Szczegol("STUDIO", film.Studio ?? "Brak danych");
            }
            else if (przedmiot is Muzyka muzyka)
            {
                Dodaj_Szczegol("WYKONAWCA", muzyka.Wykonawca);
                Dodaj_Szczegol("CZAS TRWANIA", muzyka.Czas_Trwania + " sek.");
                Dodaj_Szczegol("ALBUM", muzyka.Album ?? "Brak danych");
            }
            else if (przedmiot is Gra gra)
            {
                Dodaj_Szczegol("PRODUCENT", gra.Producent);
                Dodaj_Szczegol("PLATFORMA", gra.Platforma);
            }


        }


        private void UsunPrzedmiot_Click(object sender, RoutedEventArgs e)
        {
            if (TabelaKolekcji.SelectedItem is not MediaItem przedmiot)
            {
                return;
            }

            MessageBoxResult decyzja = MessageBox.Show(
                $"Czy na pewno chcesz usunąć przedmiot: {przedmiot.Tytul}?",
                "Potwierdzenie usunięcia",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (decyzja != MessageBoxResult.Yes)
            {
                return;
            }

            if (_manager.Usun_Przedmiot(przedmiot))
            {
                MessageBox.Show("Przedmiot został usunięty.");

                PanelSzczegolow.Visibility = Visibility.Collapsed;
                BrakWyboruText.Visibility = Visibility.Visible;

                Filtruj_Kolekcje();

                LiczbaPrzedmiotow.Text = _kolekcja.Lista_Przedmiotow.Count.ToString();

                LiczbaFilmow.Text = _kolekcja.Lista_Przedmiotow
                    .Count(item => item is Film).ToString();
            }
            else
            {
                MessageBox.Show(
                    "Nie można usunąć przedmiotu. Sprawdź, czy nie posiada historii wypożyczeń.");
            }
        }


        private void PokazZnajomych_Click(object sender, RoutedEventArgs e)
        {
            WidokKolekcji.Visibility = Visibility.Collapsed;
            WidokZnajomi.Visibility = Visibility.Visible;

            TabelaZnajomych.ItemsSource = _manager.Lista_Znajomych;
        }

        private void PokazKolekcje_Click(object sender, RoutedEventArgs e)
        {
            WidokZnajomi.Visibility = Visibility.Collapsed;
            WidokKolekcji.Visibility = Visibility.Visible;
        }


        private void DodajZnajomego_Click(object sender, RoutedEventArgs e)
        {
            DodajZnajomegoWindow okno = new DodajZnajomegoWindow(_manager);
            okno.Owner = this;

            if (okno.ShowDialog() == true)
            {
                TabelaZnajomych.ItemsSource = null;
                TabelaZnajomych.ItemsSource = _manager.Lista_Znajomych;
            }
        }


        private void WyszukiwarkaZnajomych_TextChanged(object sender, TextChangedEventArgs e)
        {
            string szukana_fraza = WyszukiwarkaZnajomychTextBox.Text.Trim();

            IEnumerable<Znajomy> wyniki = _manager.Lista_Znajomych;

            if (!string.IsNullOrWhiteSpace(szukana_fraza))
            {
                wyniki = wyniki.Where(znajomy =>
                    znajomy.Imie.Contains(szukana_fraza, StringComparison.OrdinalIgnoreCase) ||
                    znajomy.Nazwisko.Contains(szukana_fraza, StringComparison.OrdinalIgnoreCase));
            }

            TabelaZnajomych.ItemsSource = wyniki.ToList();
        }


        private void UsunZnajomego_Click(object sender, RoutedEventArgs e)
        {
            if (TabelaZnajomych.SelectedItem is not Znajomy znajomy)
            {
                MessageBox.Show("Najpierw wybierz znajomego z tabeli.");
                return;
            }

            MessageBoxResult decyzja = MessageBox.Show(
                $"Czy na pewno chcesz usunąć znajomego: {znajomy.Imie} {znajomy.Nazwisko}?",
                "Potwierdzenie usunięcia",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (decyzja != MessageBoxResult.Yes)
            {
                return;
            }

            if (_manager.Usun_Znajomego(znajomy))
            {
                MessageBox.Show("Znajomy został usunięty.");

                TabelaZnajomych.ItemsSource = null;
                TabelaZnajomych.ItemsSource = _manager.Lista_Znajomych;
            }
            else
            {
                MessageBox.Show(
                    "Nie można usunąć znajomego. Może posiadać historię wypożyczeń.");
            }
        }



    }
}