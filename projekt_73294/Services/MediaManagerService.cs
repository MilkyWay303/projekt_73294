using Microsoft.Data.Sqlite;
using projekt_73294.Models;

namespace projekt_73294.Services
{
    public class MediaManagerService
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

        public IReadOnlyList<Recenzja> Lista_Recenzji
        {
            get
            {
                return _lista_recenzji.AsReadOnly();
            }
        }
        
        public bool Dodaj_Przedmiot(MediaItem przedmiot)
        {
            if (_kolekcja.Czy_Duplikat(przedmiot))
            {
                return false;
            }

            try
            {
                _baza.Dodaj_MediaItem(przedmiot);
                _kolekcja.Dodaj_Przedmiot(przedmiot);
                return true;
            }
            catch (SqliteException)
            {
                return false;
            }
        }

        public bool Dodaj_Znajomego(Znajomy znajomy)
        {
            bool Czy_Duplikat = _lista_znajomych.Any(dane =>
                (dane.Telefon != null && znajomy.Telefon != null && dane.Telefon == znajomy.Telefon) ||
                (dane.Email != null && znajomy.Email != null &&
                string.Equals(dane.Email, znajomy.Email, StringComparison.OrdinalIgnoreCase)));

            if (Czy_Duplikat)
            {
                return false;
            }

            try
            {
                _baza.Dodaj_Znajomego(znajomy);
                _lista_znajomych.Add(znajomy);
                return true;
            }
            catch (SqliteException)
            {
                return false;
            }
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

            try
            {
                Wypozyczenie wypozyczenie = new Wypozyczenie(przedmiot, znajomy, data_wypozyczenia, termin_zwrotu);

                _baza.Dodaj_Wypozyczenie(wypozyczenie);
                _lista_wypozyczen.Add(wypozyczenie);

                return true;
            }
            catch (SqliteException)
            {
                return false;
            }
            catch (ArgumentException)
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

            try
            {
                _baza.Dodaj_Recenzje(recenzja);
                _lista_recenzji.Add(recenzja);
                return true;
            }
            catch (SqliteException)
            {
                return false;
            }
        }
        
        public bool Usun_Przedmiot(MediaItem przedmiot)
        {
            bool Czy_Ma_Recenzje = _lista_recenzji.Any(item => item.Przedmiot == przedmiot);
            bool Czy_Ma_Wypozyczenia = _lista_wypozyczen.Any(item => item.Przedmiot == przedmiot);

            try
            {
                if (!_kolekcja.Lista_Przedmiotow.Contains(przedmiot) ||
                    Czy_Ma_Recenzje ||
                    Czy_Ma_Wypozyczenia ||
                    !_baza.Usun_MediaItem(przedmiot))
                {
                    return false;
                }

                _kolekcja.Usun_Przedmiot(przedmiot);
                return true;
            }
            catch (SqliteException)
            {
                return false;
            }
        }
        
        public bool Usun_Znajomego(Znajomy znajomy)
        {
            bool Czy_Ma_Wypozyczenia = _lista_wypozyczen.Any(item => item.Znajomy == znajomy);

            try
            {
                if (!_lista_znajomych.Contains(znajomy) ||
                    Czy_Ma_Wypozyczenia ||
                    !_baza.Usun_Znajomego(znajomy))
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
        
        public bool Zwroc_Przedmiot(MediaItem przedmiot)
        {
            Wypozyczenie? Znalezione_Wypozyczenie = _lista_wypozyczen.FirstOrDefault(
                item => item.Przedmiot == przedmiot && !item.Czy_Zwrocone);

            if (Znalezione_Wypozyczenie == null)
            {
                return false;
            }

            DateTime data_zwrotu = DateTime.Now;

            try
            {
                if (!_baza.Zwroc_Wypozyczenie(Znalezione_Wypozyczenie, data_zwrotu))
                {
                    return false;
                }

                Znalezione_Wypozyczenie.Oznacz_Jako_Zwrocone(data_zwrotu);

                return true;
            }
            catch (SqliteException)
            {
                return false;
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

        public IReadOnlyList<Znajomy> Znajdz_Znajomego(string znajomy)
        {
            return _lista_znajomych.Where(dane => string.Equals(dane.Imie, znajomy, StringComparison.OrdinalIgnoreCase) || string.Equals(dane.Nazwisko, znajomy, StringComparison.OrdinalIgnoreCase) || string.Equals(dane.Email, znajomy, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        public IReadOnlyList<Wypozyczenie> Historia_Wypozyczen_Znajomego(Znajomy znajomy)
        {
            return _lista_wypozyczen.Where(dane => dane.Znajomy == znajomy).ToList();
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

        public bool Edytuj_Przedmiot(MediaItem przedmiot)
        {
            try
            {
                return _kolekcja.Lista_Przedmiotow.Contains(przedmiot) && _baza.Aktualizuj_Przedmiot(przedmiot);
            }
            catch (SqliteException)
            {
                return false;
            }
        }

        public bool Edytuj_Znajomego(Znajomy znajomy)
        {
            try
            {
                return _lista_znajomych.Contains(znajomy) && _baza.Aktualizuj_Znajomego(znajomy);
            }
            catch (SqliteException)
            {
                return false;
            }
        }

        public bool Edytuj_Recenzje(Recenzja recenzja)
        {
            try
            {
                return _lista_recenzji.Contains(recenzja) && _baza.Aktualizuj_Recenzje(recenzja);
            }
            catch (SqliteException)
            {
                return false;
            }
        }

        public void Wczytaj_Dane()
        {
            _kolekcja.Wyczysc();
            _lista_znajomych.Clear();
            _lista_recenzji.Clear();
            _lista_wypozyczen.Clear();

            List<MediaItem> przedmioty = _baza.Pobierz_MediaItems();

            foreach (MediaItem przedmiot in przedmioty)
            {
                _kolekcja.Dodaj_Przedmiot(przedmiot);
            }

            List<Znajomy> znajomi = _baza.Pobierz_Znajomych();
            _lista_znajomych.AddRange(znajomi);

            List<Recenzja> recenzje = _baza.Pobierz_Recenzje(przedmioty);
            _lista_recenzji.AddRange(recenzje);

            List<Wypozyczenie> wypozyczenia = _baza.Pobierz_Wypozyczenia(przedmioty, znajomi);
            _lista_wypozyczen.AddRange(wypozyczenia);
        }
    }
}
