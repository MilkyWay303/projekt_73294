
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

        private Recenzja? _edytowanaRecenzja;

        public DodajRecenzjeWindow(MediaManagerService manager, MediaCollection kolekcja)
        {
            InitializeComponent();

            _manager = manager;
            _kolekcja = kolekcja;

            PrzedmiotComboBox.ItemsSource = _kolekcja.Lista_Przedmiotow;
        }

        public DodajRecenzjeWindow(MediaManagerService manager, MediaCollection kolekcja,Recenzja recenzja) : this(manager, kolekcja)
        {
            _edytowanaRecenzja = recenzja;
            Title = "Edytuj recenzję";

            PrzedmiotComboBox.SelectedItem = recenzja.Przedmiot;
            OcenaComboBox.SelectedIndex = recenzja.Ocena - 1;
            TrescTextBox.Text = recenzja.Tresc;
        }

        private void Dodaj_Click(object sender, RoutedEventArgs e)
        {
            if (PrzedmiotComboBox.SelectedItem is not MediaItem przedmiot)
            {
                KomunikatWindow.Pokaz("Błąd", "Wybierz przedmiot.", this);
                return;
            }

            if (OcenaComboBox.SelectedItem is not ComboBoxItem wybrana_ocena ||
                !int.TryParse(wybrana_ocena.Content?.ToString(), out int ocena))
            {
                KomunikatWindow.Pokaz("Błąd", "Wybierz poprawną ocenę.", this);
                return;
            }

            string tresc = TrescTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(tresc))
            {
                KomunikatWindow.Pokaz("Błąd", "Wpisz treść recenzji.", this);
                return;
            }

            if (_edytowanaRecenzja != null)
            {
                int staraOcena = _edytowanaRecenzja.Ocena;
                var staraTresc = _edytowanaRecenzja.Tresc;

                _edytowanaRecenzja.Ocena = ocena;
                _edytowanaRecenzja.Tresc = tresc;

                if (_manager.Edytuj_Recenzje(_edytowanaRecenzja))
                {
                    KomunikatWindow.Pokaz("Sukces", "Recenzja została zaktualizowana.", this);
                    DialogResult = true;
                    Close();
                }
                else
                {
                    _edytowanaRecenzja.Ocena = staraOcena;
                    _edytowanaRecenzja.Tresc = staraTresc;

                    KomunikatWindow.Pokaz("Błąd", "Nie udało się zapisać zmian w bazie danych.", this);
                }
            }
            else
            {
                Recenzja nowa = new Recenzja(ocena, tresc, DateTime.Now, przedmiot);
                if (_manager.Dodaj_Recenzje(nowa))
                {
                    KomunikatWindow.Pokaz("Sukces", "Recenzja została dodana.", this);
                    DialogResult = true;
                    Close();
                }
                else
                {
                    KomunikatWindow.Pokaz("Błąd", "Nie udało się dodać recenzji.", this);
                }
            }
        }

        private void Anuluj_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
