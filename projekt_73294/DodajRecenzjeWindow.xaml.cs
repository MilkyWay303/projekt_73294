
using projekt_73294.Models;
using projekt_73294.Services;
using System;
using System.Windows;
using System.Windows.Controls;

namespace projekt_73294
{
    public partial class DodajRecenzjeWindow : Window
    {
        private readonly MediaManagerService _manager;
        private readonly MediaCollection _kolekcja;

        public DodajRecenzjeWindow(MediaManagerService manager, MediaCollection kolekcja)
        {
            InitializeComponent();

            _manager = manager;
            _kolekcja = kolekcja;

            PrzedmiotComboBox.ItemsSource = _kolekcja.Lista_Przedmiotow;
        }

        private void Dodaj_Click(object sender, RoutedEventArgs e)
        {
            if (PrzedmiotComboBox.SelectedItem is not MediaItem przedmiot)
            {
                KomunikatWindow.Pokaz("Błąd", "Wybierz przedmiot.", this);
                return;
            }

            if (OcenaComboBox.SelectedItem is not ComboBoxItem wybrana_ocena)
            {
                KomunikatWindow.Pokaz("Błąd", "Wybierz ocenę.", this);
                return;
            }

            string tresc = TrescTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(tresc))
            {
                KomunikatWindow.Pokaz("Błąd", "Wpisz treść recenzji.", this);
                return;
            }

            int ocena = int.Parse(wybrana_ocena.Content.ToString() ?? "0");

            Recenzja recenzja = new Recenzja(
                ocena,
                tresc,
                DateTime.Now,
                przedmiot);

            if (_manager.Dodaj_Recenzje(recenzja))
            {
                DialogResult = true;
                Close();
            }
            else
            {
                KomunikatWindow.Pokaz("Błąd", "Nie udało się dodać recenzji.", this);
            }
        }

        private void Anuluj_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
