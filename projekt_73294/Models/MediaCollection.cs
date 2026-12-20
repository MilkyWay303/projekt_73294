using System;
using System.Collections.Generic;
using System.Text;

namespace projekt_73294.Models
{
    public class MediaCollection
    {
        private List<MediaItem> _lista_przedmiotow = new List<MediaItem>();

        public IReadOnlyList<MediaItem> Lista_Przedmiotow
        {
            get
            {
                return _lista_przedmiotow.AsReadOnly();
            }
        }

        public bool Dodaj_Przedmiot(MediaItem przedmiot)
        {
            bool sprawdzenie = Czy_Duplikat(przedmiot);

            if (sprawdzenie)
            {
                return false;
            }
            else
            {
                _lista_przedmiotow.Add(przedmiot);
                return true;
            }
        }

        public bool Czy_Duplikat(MediaItem przedmiot)
        {
            return _lista_przedmiotow.Any(element => element.GetType() == przedmiot.GetType() && element.Tytul == przedmiot.Tytul && element.Data_Wydania == przedmiot.Data_Wydania && element.Rodzaj == przedmiot.Rodzaj);
        }

        public bool Usun_Przedmiot(MediaItem przedmiot)
        {
            bool Czy_Usuniete = _lista_przedmiotow.Remove(przedmiot);

            return Czy_Usuniete;
        }

        public IReadOnlyList<MediaItem> Znajdz_Po_Tytule(string tytul)
        {
            return _lista_przedmiotow.Where(szukane => string.Equals(szukane.Tytul, tytul, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        public IReadOnlyList<MediaItem> Filtruj_Po_Formacie(Format rodzaj)
        {
            return _lista_przedmiotow.Where(szukane => szukane.Rodzaj == rodzaj).ToList();
        }

        public IReadOnlyList<MediaItem> Filtruj_Po_Typie(Type typ)
        {
            return _lista_przedmiotow.Where(szukana => szukana.GetType() == typ).ToList();
        }

        public void Wyczysc()
        {
            _lista_przedmiotow.Clear(); 
        }

    }
}
