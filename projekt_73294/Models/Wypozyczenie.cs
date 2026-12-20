using System;
using System.Collections.Generic;
using System.Text;

namespace projekt_73294.Models
{
    public class Wypozyczenie
    {
        public int Id { get; private set; }

        public bool Czy_Zwrocone
        {
            get
            {
                return Data_Zwrotu.HasValue;
            }
        }
        public MediaItem Przedmiot { get; private set; }

        public Znajomy Znajomy { get; private set; }

        public DateTime Data_Wypozyczenia { get; private set; }

        public DateTime Termin_Zwrotu { get; private set; }

        public DateTime? Data_Zwrotu { get; private set; }

        public Wypozyczenie(MediaItem przedmiot, Znajomy znajomy, DateTime data_wypozyczenia, DateTime termin_zwrotu)
        {
            Przedmiot = przedmiot;
            Znajomy = znajomy;
            Data_Wypozyczenia = data_wypozyczenia;

            if (Data_Wypozyczenia > termin_zwrotu)
            {
                throw new ArgumentException("Termin zwrotu nie może być wcześniejszy niż data wypożyczenia.", nameof(termin_zwrotu));
            }
            Termin_Zwrotu = termin_zwrotu;
        }

        public void Oznacz_Jako_Zwrocone(DateTime data_zwrotu)
        {
            if (!Czy_Zwrocone)
            {
                Data_Zwrotu = data_zwrotu;
            }
        }

        public string StatusTekst => Czy_Zwrocone ? "Zwrócone" : "Wypożyczone";

        internal void Ustaw_Id(int id)
        {
            Id = id;
        }
    }
}

