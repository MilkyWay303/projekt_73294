using System;
using System.Collections.Generic;
using System.Text;

namespace projekt_73294.Models
{
    public enum Format
    {
        Fizyczne,
        Cyfrowe,
    }

    public abstract class MediaItem
    {
        public int Id { get; private set; }
        public string Tytul { get; set; }

        public int Data_Wydania { get; set; }
        public string Gatunek { get; set; }
        public string? Opis { get; set; }

        public Format Rodzaj { get; set; }

        public abstract string Typ { get; }

        protected MediaItem(string tytul, int data_wydania, string gatunek, string? opis, Format rodzaj)
        {
            Tytul = tytul;
            Data_Wydania = data_wydania;
            Gatunek = gatunek;
            Opis = opis;
            Rodzaj = rodzaj;
        }

        public abstract string Wyswietl_Szczegoly();

        public abstract Dictionary<string, string> Pobierz_Szczegoly();

        internal void Ustaw_Id(int id)
        {
            Id = id;
        }
    }
}