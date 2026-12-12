using Microsoft.Data.Sqlite;
using projekt_73294.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace projekt_73294.Services
{
    class MediaManagerService
    {
        private readonly MediaCollection _kolekcja;

        private readonly DatabaseManager _baza;

        private readonly List<Znajomy> _lista_znajomych;

        private readonly List<Wypozyczenie> _lista_wypozyczen;

        private readonly List<Recenzja> _lista_recenzji;

        public MediaManagerService(MediaCollection kolekcja, DatabaseManager baza)
        {
            _kolekcja = kolekcja;
            _baza = baza;
            _lista_znajomych = new List<Znajomy>();
            _lista_wypozyczen = new List<Wypozyczenie>();
            _lista_recenzji = new List<Recenzja>();
        }

        public IReadOnlyList<Znajomy> Lista_Znajomych
        {
            get
            {
                return _lista_znajomych.AsReadOnly();
            }
        }

        public IReadOnlyList<Wypozyczenie> Lista_Wypozyczen
        {
            get
            {
                return _lista_wypozyczen.AsReadOnly();
            }
        }

        public bool Dodaj_Znajomego(Znajomy znajomy)
        {
            bool Czy_Duplikat = _lista_znajomych.Any(dane => (dane.Telefon != null) && (znajomy.Telefon != null) && (dane.Telefon == znajomy.Telefon) || (dane.Email != null) && (znajomy.Email != null) && (string.Equals(dane.Email, znajomy.Email, StringComparison.OrdinalIgnoreCase)));

            if (Czy_Duplikat)
            {
                return false;
            }
            else
            {
                _baza.Dodaj_Znajomego(znajomy);
                _lista_znajomych.Add(znajomy);
                return true;
            }
        }

        public bool Usun_Znajomego(Znajomy znajomy)
        {
            bool Czy_Aktywne_Wypozyczenie = _lista_wypozyczen.Any(item => item.Znajomy == znajomy && !item.Czy_Zwrocone);
            try
            {
                if (!_lista_znajomych.Contains(znajomy) || Czy_Aktywne_Wypozyczenie || !_baza.Usun_Znajomego(znajomy))
                {
                    return false;
                }
                else
                {
                    _lista_znajomych.Remove(znajomy);
                    return true;
                }
            }
            catch (SqliteException)
            {
                return false;
            }
        }

        public IReadOnlyList<Znajomy> Znajdz_Znajomego(string znajomy)
        {
            return _lista_znajomych.Where(dane => string.Equals(dane.Imie, znajomy, StringComparison.OrdinalIgnoreCase) || string.Equals(dane.Nazwisko, znajomy, StringComparison.OrdinalIgnoreCase) || string.Equals(dane.Email, znajomy, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        public IReadOnlyList<Wypozyczenie> Historia_Wypozyczen_Znajomego(Znajomy znajomy)
        {
            return _lista_wypozyczen.Where(dane => dane.Znajomy == znajomy).ToList();
        }

        public bool Wypozycz_Przedmiot(MediaItem przedmiot, Znajomy znajomy, DateTime data_wypozyczenia, DateTime termin_zwrotu)
        {
            bool Czy_Znajomy_Istnieje = _lista_znajomych.Any(dane => dane == znajomy);

            bool Czy_Przedmiot_Jest = _kolekcja.Lista_Przedmiotow.Any(item => item == przedmiot);

            bool Czy_Przedmiot_Wypozyczony = _lista_wypozyczen.Any(item => item.Przedmiot == przedmiot && !item.Czy_Zwrocone);

            if (!Czy_Znajomy_Istnieje || !Czy_Przedmiot_Jest || przedmiot.Rodzaj == Format.Cyfrowe || Czy_Przedmiot_Wypozyczony)
            {
                return false;
            }
            Wypozyczenie wypozyczenie = new Wypozyczenie(przedmiot, znajomy, data_wypozyczenia, termin_zwrotu);
            _baza.Dodaj_Wypozyczenie(wypozyczenie);
            _lista_wypozyczen.Add(wypozyczenie);
            return true;
        }

        public bool Zwroc_Przedmiot(MediaItem przedmiot)
        {
            Wypozyczenie? Znalezione_Wypozyczenie = _lista_wypozyczen.FirstOrDefault(item => item.Przedmiot == przedmiot && !item.Czy_Zwrocone);
            
            if (Znalezione_Wypozyczenie == null || !_baza.Zwroc_Wypozyczenie(Znalezione_Wypozyczenie))
            {
                return false;
            }
            Znalezione_Wypozyczenie.Oznacz_Jako_Zwrocone();
            return true;
        }

        public Wypozyczenie? Znajdz_Wypozyczenie(MediaItem przedmiot)
        {
            Wypozyczenie? Znalezione_Wypozyczenie = _lista_wypozyczen.FirstOrDefault(item => item.Przedmiot == przedmiot && !item.Czy_Zwrocone);

            if (Znalezione_Wypozyczenie == null)
            {
                return null;
            }
            return Znalezione_Wypozyczenie;
        }

        public bool Dodaj_Przedmiot(MediaItem przedmiot)
        {
            if (_kolekcja.Czy_Duplikat(przedmiot))
            {
                return false;
            }
            else
            {
                _baza.Dodaj_MediaItem(przedmiot);
                _kolekcja.Dodaj_Przedmiot(przedmiot);
                return true;
            }
        }

        public bool Usun_Przedmiot(MediaItem przedmiot)
        {
            try
            {
                if (!_baza.Usun_MediaItem(przedmiot))
                {
                    return false;
                }
                else
                {
                    _kolekcja.Usun_Przedmiot(przedmiot);
                    return true;
                }
            }
            catch (SqliteException)
            {
                return false;
            }
        }

        public bool Dodaj_Recenzje(Recenzja recenzja)
        {
            bool Czy_Istnieje = _kolekcja.Lista_Przedmiotow.Any(item => item == recenzja.Przedmiot);

            if (!Czy_Istnieje)
            {
                return false;
            }
            else
            {
                _baza.Dodaj_Recenzje(recenzja);
                _lista_recenzji.Add(recenzja);
                return true;
            }
        }

        public bool Usun_Recenzje(Recenzja recenzja)
        {
            try
            {
                if (!_lista_recenzji.Contains(recenzja) || !_baza.Usun_Recenzje(recenzja))
                {
                    return false;
                }
                else
                {
                    _lista_recenzji.Remove(recenzja);
                    return true;
                }
            }
            catch (SqliteException)
            {
                return false;
            }
        }
    }
}
