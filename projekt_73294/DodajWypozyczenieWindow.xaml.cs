using projekt_73294.Models;
using projekt_73294.Services;
using System;
using System.Linq;
using System.Windows;

namespace projekt_73294
{
    public partial class DodajWypozyczenieWindow : Window
    {
        private readonly MediaManagerService _manager;

        public DodajWypozyczenieWindow(MediaManagerService manager, MediaCollection kolekcja)
        {
            InitializeComponent();

            _manager = manager;

            PrzedmiotComboBox.ItemsSource = kolekcja.Lista_Przedmiotow
                .Where(przedmiot => przedmiot.Rodzaj == Format.Fizyczne)
                .ToList();

            ZnajomyComboBox.ItemsSource = _manager.Lista_Znajomych;

            DataWypozyczeniaPicker.SelectedDate = DateTime.Today;
            TerminZwrotuPicker.SelectedDate = DateTime.Today.AddDays(14);
        }

        private void Dodaj_Click(object sender, RoutedEventArgs e)
        {
            if (PrzedmiotComboBox.SelectedItem is not MediaItem przedmiot)
            {
                KomunikatWindow.Pokaz("Błąd", "Wybierz przedmiot.", this);
                return;
            }

            if (ZnajomyComboBox.SelectedItem is not Znajomy znajomy)
            {
                KomunikatWindow.Pokaz("Błąd", "Wybierz znajomego.", this);
                return;
            }

            if (DataWypozyczeniaPicker.SelectedDate == null ||
                TerminZwrotuPicker.SelectedDate == null)
            {
                KomunikatWindow.Pokaz("Błąd", "Wybierz obie daty.", this);
                return;
            }

            DateTime data_wypozyczenia = DataWypozyczeniaPicker.SelectedDate.Value;
            DateTime termin_zwrotu = TerminZwrotuPicker.SelectedDate.Value;

            if (termin_zwrotu < data_wypozyczenia)
            {
                KomunikatWindow.Pokaz("Błąd", "Termin zwrotu nie może być wcześniejszy niż data wypożyczenia.", this);
                return;
            }

            bool wynik = _manager.Wypozycz_Przedmiot(
                przedmiot,
                znajomy,
                data_wypozyczenia,
                termin_zwrotu);

            if (!wynik)
            {
                KomunikatWindow.Pokaz("Błąd", "Nie można wypożyczyć tego przedmiotu. Sprawdź, czy nie jest już wypożyczony.", this);
                return;
            }

            DialogResult = true;
            Close();
        }

        private void Anuluj_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
