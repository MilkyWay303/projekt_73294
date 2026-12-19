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

            LiczbaGier.Text = _kolekcja.Lista_Przedmiotow
    .Count(item => item is Gra).ToString();

            LiczbaMuzyki.Text = _kolekcja.Lista_Przedmiotow
                .Count(item => item is Muzyka).ToString();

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

            if (!KomunikatWindow.Potwierdz("Potwierdzenie usunięcia", $"Czy na pewno chcesz usunąć przedmiot: {przedmiot.Tytul}?", czyUsun: true, this))
            {
                return;
            }

            if (_manager.Usun_Przedmiot(przedmiot))
            {
                KomunikatWindow.Pokaz("Sukces", "Przedmiot został usunięty.", this);

                PanelSzczegolow.Visibility = Visibility.Collapsed;
                BrakWyboruText.Visibility = Visibility.Visible;

                Filtruj_Kolekcje();

                LiczbaPrzedmiotow.Text = _kolekcja.Lista_Przedmiotow.Count.ToString();

                LiczbaFilmow.Text = _kolekcja.Lista_Przedmiotow
                    .Count(item => item is Film).ToString();
            }
            else
            {
                KomunikatWindow.Pokaz("Błąd", "Nie można usunąć przedmiotu. Sprawdź, czy nie posiada historii wypożyczeń.", this);
            }
        }

        private void PokazKolekcje_Click(object sender, RoutedEventArgs e)
        {
            WidokKolekcji.Visibility = Visibility.Visible;
            WidokZnajomi.Visibility = Visibility.Collapsed;
            WidokWypozyczenia.Visibility = Visibility.Collapsed;
            WidokRecenzje.Visibility = Visibility.Collapsed;

            UstawAktywnyPrzycisk(PrzyciskKolekcja);
        }

        private void PokazZnajomych_Click(object sender, RoutedEventArgs e)
        {
            WidokKolekcji.Visibility = Visibility.Collapsed;
            WidokZnajomi.Visibility = Visibility.Visible;
            WidokWypozyczenia.Visibility = Visibility.Collapsed;
            WidokRecenzje.Visibility = Visibility.Collapsed;

            UstawAktywnyPrzycisk(PrzyciskZnajomi);

            foreach (Znajomy znajomy in _manager.Lista_Znajomych)
            {
                znajomy.LiczbaAktywnychWypozyczen = _manager.Lista_Wypozyczen
                    .Count(w => w.Znajomy.Id == znajomy.Id && !w.Czy_Zwrocone);
            }

            TabelaZnajomych.ItemsSource = _manager.Lista_Znajomych;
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
                KomunikatWindow.Pokaz("Błąd", "Najpierw wybierz znajomego z tabeli.", this);
                return;
            }

            if (!KomunikatWindow.Potwierdz("Potwierdzenie usunięcia", $"Czy na pewno chcesz usunąć znajomego: {znajomy.Imie} {znajomy.Nazwisko}?", czyUsun: true, this))
            {
                return;
            }


            if (_manager.Usun_Znajomego(znajomy))
            {
                KomunikatWindow.Pokaz("Sukces", "Znajomy został usunięty.", this);

                TabelaZnajomych.ItemsSource = null;
                TabelaZnajomych.ItemsSource = _manager.Lista_Znajomych;
            }
            else
            {
                KomunikatWindow.Pokaz("Błąd", "Nie można usunąć znajomego. Może posiadać historię wypożyczeń.", this);
            }
        }

        private void PokazWypozyczenia_Click(object sender, RoutedEventArgs e)
        {
            WidokKolekcji.Visibility = Visibility.Collapsed;
            WidokZnajomi.Visibility = Visibility.Collapsed;
            WidokWypozyczenia.Visibility = Visibility.Visible;
            WidokRecenzje.Visibility = Visibility.Collapsed;

            UstawAktywnyPrzycisk(PrzyciskWypozyczenia);

            Odswiez_Wypozyczenia();
        }


        private void DodajWypozyczenie_Click(object sender, RoutedEventArgs e)
        {
            DodajWypozyczenieWindow okno = new DodajWypozyczenieWindow(_manager, _kolekcja);
            okno.Owner = this;

            if (okno.ShowDialog() == true)
            {
                Odswiez_Wypozyczenia();
                LiczbaWypozyczen.Text = _manager.Lista_Wypozyczen
                    .Count(item => !item.Czy_Zwrocone).ToString();

                KomunikatWindow.Pokaz("Sukces", "Przedmiot został wypożyczony.", this);
            }
        }

        private void Odswiez_Wypozyczenia()
        {
            TabelaWypozyczen.ItemsSource = null;
            TabelaWypozyczen.ItemsSource = _manager.Lista_Wypozyczen;

            LiczbaAktywnychWypozyczen.Text = _manager.Lista_Wypozyczen
                .Count(item => !item.Czy_Zwrocone).ToString();
        }

        private void ZwrocPrzedmiot_Click(object sender, RoutedEventArgs e)
        {
            if (TabelaWypozyczen.SelectedItem is not Wypozyczenie wypozyczenie)
            {
                KomunikatWindow.Pokaz("Błąd", "Wybierz wypożyczenie z tabeli.", this);
                return;
            }

            if (wypozyczenie.Czy_Zwrocone)
            {
                KomunikatWindow.Pokaz("Błąd", "Ten przedmiot został już zwrócony.", this);
                return;
            }

            bool wynik = _manager.Zwroc_Przedmiot(wypozyczenie.Przedmiot);

            if (wynik)
            {
                Odswiez_Wypozyczenia();

                LiczbaWypozyczen.Text = _manager.Lista_Wypozyczen
                    .Count(item => !item.Czy_Zwrocone).ToString();

                KomunikatWindow.Pokaz("Sukces", "Przedmiot został zwrócony.", this);
            }
            else
            {
                KomunikatWindow.Pokaz("Błąd", "Nie udało się zwrócić przedmiotu.");
            }
        }

        private void PokazRecenzje_Click(object sender, RoutedEventArgs e)
        {
            WidokKolekcji.Visibility = Visibility.Collapsed;
            WidokZnajomi.Visibility = Visibility.Collapsed;
            WidokWypozyczenia.Visibility = Visibility.Collapsed;
            WidokRecenzje.Visibility = Visibility.Visible;

            UstawAktywnyPrzycisk(PrzyciskRecenzje);

            Odswiez_Recenzje();
        }

        private void Odswiez_Recenzje()
        {
            TabelaRecenzji.ItemsSource = null;
            TabelaRecenzji.ItemsSource = _manager.Lista_Recenzji;

            LiczbaRecenzji.Text = _manager.Lista_Recenzji.Count.ToString();
        }

        private void DodajRecenzje_Click(object sender, RoutedEventArgs e)
        {
            DodajRecenzjeWindow okno = new DodajRecenzjeWindow(_manager, _kolekcja);
            okno.Owner = this;

            if (okno.ShowDialog() == true)
            {
                Odswiez_Recenzje();
                KomunikatWindow.Pokaz("Sukces", "Recenzja została dodana.", this);
            }
        }

        private void UsunRecenzje_Click(object sender, RoutedEventArgs e)
        {
            if (TabelaRecenzji.SelectedItem is not Recenzja recenzja)
            {
                KomunikatWindow.Pokaz("Błąd", "Najpierw wybierz recenzję z tabeli.", this);
                return;
            }

            if (!KomunikatWindow.Potwierdz("Usuwanie", "Czy na pewno chcesz usunąć tą recenzje?", czyUsun: true, this))
            {
                return;
            }

            if (_manager.Usun_Recenzje(recenzja))
            {
                Odswiez_Recenzje();
                KomunikatWindow.Pokaz("Sukces", "Recenzja została usunięta.", this);
            }
            else
            {
                KomunikatWindow.Pokaz("Błąd", "Nie udało się usunąć recenzji.", this);
            }
        }

        private void UstawAktywnyPrzycisk(Button aktywny)
        {
            PrzyciskKolekcja.Background = Brushes.Transparent;
            PrzyciskZnajomi.Background = Brushes.Transparent;
            PrzyciskWypozyczenia.Background = Brushes.Transparent;
            PrzyciskRecenzje.Background = Brushes.Transparent;

            PrzyciskKolekcja.Foreground = new SolidColorBrush(
                (Color)ColorConverter.ConvertFromString("#A7AAB6"));

            PrzyciskZnajomi.Foreground = new SolidColorBrush(
                (Color)ColorConverter.ConvertFromString("#A7AAB6"));

            PrzyciskWypozyczenia.Foreground = new SolidColorBrush(
                (Color)ColorConverter.ConvertFromString("#A7AAB6"));

            PrzyciskRecenzje.Foreground = new SolidColorBrush(
                (Color)ColorConverter.ConvertFromString("#A7AAB6"));

            aktywny.Background = new SolidColorBrush(
                (Color)ColorConverter.ConvertFromString("#302B50"));

            aktywny.Foreground = new SolidColorBrush(
                (Color)ColorConverter.ConvertFromString("#B6ACFF"));
        }

    }
}