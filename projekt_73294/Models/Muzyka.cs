using System;
using System.Collections.Generic;
using System.Text;

namespace projekt_73294.Models
{
    public class Muzyka : MediaItem
    {
        public string Wykonawca { get; set; }

        public int Czas_Trwania { get; set; }

        public string? Album { get; set; }

        public Muzyka(string tytul, int data_wydania, string gatunek, string? opis, Format rodzaj, string wykonawca, int czas_trwania, string? album) : base(tytul, data_wydania, gatunek, opis, rodzaj)
        {
            Wykonawca = wykonawca;
            Czas_Trwania = czas_trwania;
            Album = album;
        }

        public override string Typ => "Muzyka";

        public override string Wyswietl_Szczegoly()
        {
            return $"Tytuł: {Tytul}\n Wykonawca: {Wykonawca}\n Czas trwania: {Czas_Trwania}\n Rok Wydania: {Data_Wydania}\n Album: {Album}";
        }

        public override Dictionary<string, string> Pobierz_Szczegoly()
        {
            return new Dictionary<string, string>
            {
                { "WYKONAWCA", Wykonawca },
                { "CZAS TRWANIA", Czas_Trwania + " sek." },
                { "ALBUM", Album ?? "Brak danych" }
            };
        }
    }
}