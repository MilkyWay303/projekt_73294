using System;
using System.Collections.Generic;
using System.Text;

namespace projekt_73294.Models
{
    public class Film : MediaItem
    {
        public string Rezyser { get; set; }

        public int Czas_Trwania { get; set; }

        public string? Studio { get; set; }

        public Film(string tytul, int data_wydania, string gatunek, string? opis, Format rodzaj, string rezyser, int czas_trwania, string? studio) : base(tytul, data_wydania, gatunek, opis, rodzaj)
        {
            Rezyser = rezyser;
            Czas_Trwania = czas_trwania;
            Studio = studio;
        }

        public override string Typ => "Film";

        public override string Wyswietl_Szczegoly()
        {
            return $"Tytuł: {Tytul}\n Reżyser: {Rezyser}\n Czas trwania: {Czas_Trwania}\n Rok Wydania: {Data_Wydania}\n Studio: {Studio}";
        }

        public override Dictionary<string, string> Pobierz_Szczegoly()
        {
            return new Dictionary<string, string>
            {
                { "REŻYSER", Rezyser },
                { "CZAS TRWANIA", Czas_Trwania + " min" },
                { "STUDIO", Studio ?? "Brak danych" }
            };
        }
    }
}