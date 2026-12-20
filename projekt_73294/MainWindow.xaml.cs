using projekt_73294.Models;
using projekt_73294.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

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
            _kolekcja = new MediaCollection();
            _manager = new MediaManagerService(_kolekcja, _baza);

            try
            {
                _baza.Utworz_Tabele();
                _manager.Wczytaj_Dane();
            }
            catch (Exception ex)
            {
                KomunikatWindow.Pokaz(
                    "Błąd uruchamiania",
                    $"Nie udało się wczytać bazy danych.\n\nSzczegóły: {ex.Message}");
                Application.Current.Shutdown();
                return;
            }

            TabelaKolekcji.ItemsSource = _kolekcja.Lista_Przedmiotow;

            Odswiez_Statystyki();
            UstawAktywnyPrzycisk(PrzyciskKolekcja);
        }

        private void Odswiez_Statystyki()
        {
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
                Odswiez_Statystyki();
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
            string? wybrany_typ = ((ComboBoxItem)FiltrTypuComboBox.SelectedItem).Content?.ToString();

            IEnumerable<MediaItem> wyniki = _kolekcja.Lista_Przedmiotow;

            if (!string.IsNullOrWhiteSpace(szukany_tytul))
            {
                wyniki = wyniki.Where(item =>
                    item.Tytul.Contains(szukany_tytul, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(wybrany_typ) && wybrany_typ != "Wszystkie typy")
            {
                wyniki = wyniki.Where(item => item.Typ == wybrany_typ);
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

            foreach (KeyValuePair<string, string> szczegol in przedmiot.Pobierz_Szczegoly())
            {
                Dodaj_Szczegol(szczegol.Key, szczegol.Value);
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
                Odswiez_Statystyki();
            }
            else
            {
                KomunikatWindow.Pokaz("Błąd", "Nie można usunąć przedmiotu. Sprawdź, czy nie posiada recenzji lub historii wypożyczeń.", this);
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
            Filtruj_Znajomych();
        }
        private void Filtruj_Znajomych()
        {
            if (_manager == null)
            {
                return;
            }

            foreach (Znajomy znajomy in _manager.Lista_Znajomych)
            {
                znajomy.LiczbaAktywnychWypozyczen = _manager.Lista_Wypozyczen
                    .Count(w => w.Znajomy.Id == znajomy.Id && !w.Czy_Zwrocone);
            }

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

        private void DodajZnajomego_Click(object sender, RoutedEventArgs e)
        {
            DodajZnajomegoWindow okno = new DodajZnajomegoWindow(_manager);
            okno.Owner = this;

            if (okno.ShowDialog() == true)
            {
                Filtruj_Znajomych();
            }
        }


        private void WyszukiwarkaZnajomych_TextChanged(object sender, TextChangedEventArgs e)
        {
            Filtruj_Znajomych();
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
                Filtruj_Znajomych();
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
                Odswiez_Statystyki();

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
                Odswiez_Statystyki();

                KomunikatWindow.Pokaz("Sukces", "Przedmiot został zwrócony.", this);
            }
            else
            {
                KomunikatWindow.Pokaz("Błąd", "Nie udało się zwrócić przedmiotu.", this);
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
            }
        }

        private void UsunRecenzje_Click(object sender, RoutedEventArgs e)
        {
            if (TabelaRecenzji.SelectedItem is not Recenzja recenzja)
            {
                KomunikatWindow.Pokaz("Błąd", "Najpierw wybierz recenzję z tabeli.", this);
                return;
            }

            if (!KomunikatWindow.Potwierdz("Usuwanie", "Czy na pewno chcesz usunąć tę recenzję?", czyUsun: true, this))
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

        private void EdytujPrzedmiot_Click(object sender, RoutedEventArgs e)
        {
            if (TabelaKolekcji.SelectedItem is not MediaItem przedmiot)
            {
                KomunikatWindow.Pokaz("Błąd", "Najpierw wybierz przedmiot z tabeli.", this);
                return;
            }

            var okno = new DodajPrzedmiotWindow(_manager, przedmiot) { Owner = this };
            if (okno.ShowDialog() == true)
            {
                Filtruj_Kolekcje();
                Odswiez_Statystyki();
                TabelaKolekcji.SelectedItem = przedmiot;
            }
        }

        private void EdytujZnajomego_Click(object sender, RoutedEventArgs e)
        {
            if (TabelaZnajomych.SelectedItem is not Znajomy znajomy)
            {
                KomunikatWindow.Pokaz("Błąd", "Najpierw wybierz znajomego z tabeli.", this);
                return;
            }

            var okno = new DodajZnajomegoWindow(_manager, znajomy) { Owner = this };
            if (okno.ShowDialog() == true)
            {
                Filtruj_Znajomych();
            }
        }

        private void EdytujRecenzje_Click(object sender, RoutedEventArgs e)
        {
            if (TabelaRecenzji.SelectedItem is not Recenzja recenzja)
            {
                KomunikatWindow.Pokaz("Błąd", "Najpierw wybierz recenzję z tabeli.", this);
                return;
            }

            var okno = new DodajRecenzjeWindow(_manager, _kolekcja, recenzja) { Owner = this };
            if (okno.ShowDialog() == true)
            {
                Odswiez_Recenzje();
            }
        }
    }
}