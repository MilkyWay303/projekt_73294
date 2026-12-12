using Microsoft.Data.Sqlite;
using projekt_73294.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows.Documents;
using System.Windows.Input;

namespace projekt_73294.Services
{
    public class DatabaseManager
    {
        private readonly string _sciezka_bazy;

        public DatabaseManager()
        {
            _sciezka_bazy = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "MediaCollection.db") ;
        }

        private SqliteConnection Utworz_Polaczenie()
        {
            SqliteConnection polaczenie = new SqliteConnection($"Data Source={_sciezka_bazy}");
            return polaczenie;
        }

        private SqliteConnection Otworz_Polaczenie()
        {
            SqliteConnection otwarcie = Utworz_Polaczenie();
            otwarcie.Open();
            SqliteCommand pragma = new SqliteCommand("PRAGMA foreign_keys = ON", otwarcie);
            pragma.ExecuteNonQuery();
            return otwarcie;
        }


        public void Utworz_Tabele()
        {
            using (SqliteConnection polaczenia_tabela = Otworz_Polaczenie())
            {
                SqliteCommand komenda_media = new SqliteCommand(
                    "CREATE TABLE IF NOT EXISTS MediaItems (Id INTEGER PRIMARY KEY AUTOINCREMENT, Tytul TEXT NOT NULL, Data_Wydania INTEGER NOT NULL, Gatunek TEXT NOT NULL, Opis TEXT, Rodzaj TEXT NOT NULL, Typ TEXT NOT NULL)", polaczenia_tabela);
                komenda_media.ExecuteNonQuery();

                SqliteCommand komenda_znajomi = new SqliteCommand(
                    "CREATE TABLE IF NOT EXISTS Znajomi (Id INTEGER PRIMARY KEY AUTOINCREMENT, Imie TEXT NOT NULL, Nazwisko TEXT NOT NULL, Telefon TEXT, Email TEXT)", polaczenia_tabela);
                komenda_znajomi.ExecuteNonQuery();

                SqliteCommand komenda_recenzje = new SqliteCommand(
                    "CREATE TABLE IF NOT EXISTS Recenzje (Id INTEGER PRIMARY KEY AUTOINCREMENT, Tresc TEXT, Data_Wystawienia TEXT, Ocena INTEGER, Przedmiot INTEGER NOT NULL REFERENCES MediaItems(Id))", polaczenia_tabela);
                komenda_recenzje.ExecuteNonQuery();

                SqliteCommand komenda_wypozyczenia = new SqliteCommand(
                    "CREATE TABLE IF NOT EXISTS Wypozyczenia (Id INTEGER PRIMARY KEY AUTOINCREMENT, Przedmiot INTEGER NOT NULL REFERENCES MediaItems(Id), Znajomy INTEGER NOT NULL REFERENCES Znajomi(Id), Data_Wypozyczenia TEXT NOT NULL, Termin_Zwrotu TEXT NOT NULL, Data_Zwrotu TEXT NULL)", polaczenia_tabela);
                komenda_wypozyczenia.ExecuteNonQuery();
            }
        }

        public int Dodaj_MediaItem(MediaItem przedmiot)
        {
            using (SqliteConnection polaczenia_tabela = Otworz_Polaczenie())
            {
                using (SqliteCommand komenda_dodanie = new SqliteCommand("INSERT INTO MediaItems (Tytul, Data_Wydania, Gatunek, Opis, Rodzaj, Typ) VALUES (@Tytul, @Data_Wydania, @Gatunek, @Opis, @Rodzaj, @Typ)", polaczenia_tabela))
                {
                    komenda_dodanie.Parameters.AddWithValue("@Tytul", przedmiot.Tytul);
                    komenda_dodanie.Parameters.AddWithValue("@Data_Wydania", przedmiot.Data_Wydania);
                    komenda_dodanie.Parameters.AddWithValue("@Gatunek", przedmiot.Gatunek);
                    komenda_dodanie.Parameters.AddWithValue("@Opis", przedmiot.Opis);
                    komenda_dodanie.Parameters.AddWithValue("@Rodzaj", przedmiot.Rodzaj.ToString());
                    string typ;
                    if (przedmiot is Film)
                    {
                        typ = "Film";
                        komenda_dodanie.Parameters.AddWithValue("@Typ", typ);
                    }
                    else if (przedmiot is Gra)
                    {
                        typ = "Gra";
                        komenda_dodanie.Parameters.AddWithValue("@Typ", typ);
                    }
                    else if (przedmiot is Muzyka)
                    {
                        typ = "Muzyka";
                        komenda_dodanie.Parameters.AddWithValue("@Typ", typ);
                    }
                    else
                    {
                        throw new ArgumentException("Wytąpił Błąd");
                    }
                    komenda_dodanie.ExecuteNonQuery();
                }
                using (SqliteCommand komenda_zwracanie = new SqliteCommand("Select last_insert_rowid()", polaczenia_tabela))
                {
                    object? wynik = komenda_zwracanie.ExecuteScalar();
                    int id = Convert.ToInt32(wynik);
                    przedmiot.Ustaw_Id(id);
                    return id;
                }
            }
        }

        public bool Usun_MediaItem(MediaItem przedmiot)
        {
            using (SqliteConnection polaczenia_tabela = Otworz_Polaczenie())
            {
                int pobrane_id = przedmiot.Id;
                
                using (SqliteCommand komenda_usuwanie = new SqliteCommand("DELETE FROM MediaItems WHERE Id = @Id", polaczenia_tabela))
                {
                    komenda_usuwanie.Parameters.AddWithValue("@Id", pobrane_id);
                    int wynik = komenda_usuwanie.ExecuteNonQuery();
                    if (wynik > 0)
                    {
                        return true;
                    }
                    return false;
                }
            }
        }

        public int Dodaj_Znajomego(Znajomy znajomy)
        {
            using (SqliteConnection polaczenia_tabela = Otworz_Polaczenie())
            {
                using (SqliteCommand komenda_dodanie = new SqliteCommand("INSERT INTO Znajomi (Imie, Nazwisko, Telefon, Email) VALUES (@Imie, @Nazwisko, @Telefon, @Email)", polaczenia_tabela))
                {
                    komenda_dodanie.Parameters.AddWithValue("@Imie", znajomy.Imie);
                    komenda_dodanie.Parameters.AddWithValue("@Nazwisko", znajomy.Nazwisko);
                    komenda_dodanie.Parameters.AddWithValue("@Telefon", znajomy.Telefon);
                    komenda_dodanie.Parameters.AddWithValue("@Email", znajomy.Email);

                    komenda_dodanie.ExecuteNonQuery();
                }
                using (SqliteCommand komenda_zwracanie = new SqliteCommand("Select last_insert_rowid()", polaczenia_tabela))
                {
                    object? wynik = komenda_zwracanie.ExecuteScalar();
                    int id = Convert.ToInt32(wynik);
                    znajomy.Ustaw_Id(id);
                    return id;
                }
            }
        }

        public bool Usun_Znajomego(Znajomy znajomy)
        {
            using (SqliteConnection polaczenia_tabela = Otworz_Polaczenie())
            {
                int pobrane_id = znajomy.Id;

                using (SqliteCommand komenda_usuwanie = new SqliteCommand("DELETE FROM Znajomi WHERE Id = @Id", polaczenia_tabela))
                {
                    komenda_usuwanie.Parameters.AddWithValue("@Id", pobrane_id);
                    int wynik = komenda_usuwanie.ExecuteNonQuery();
                    if (wynik > 0)
                    {
                        return true;
                    }
                    return false;
                }
            }
        }

        public int Dodaj_Recenzje(Recenzja recenzja)
        {
            using (SqliteConnection polaczenia_tabela = Otworz_Polaczenie())
            {
                using (SqliteCommand komenda_dodanie = new SqliteCommand("INSERT INTO Recenzje (Tresc, Data_Wystawienia, Ocena, Przedmiot) VALUES (@Tresc, @Data_Wystawienia, @Ocena, @Przedmiot)", polaczenia_tabela))
                {
                    komenda_dodanie.Parameters.AddWithValue("@Tresc", recenzja.Tresc);
                    komenda_dodanie.Parameters.AddWithValue("@Data_Wystawienia", recenzja.Data_Wystawienia.ToString("O"));
                    komenda_dodanie.Parameters.AddWithValue("@Ocena", recenzja.Ocena);
                    komenda_dodanie.Parameters.AddWithValue("@Przedmiot", recenzja.Przedmiot.Id);

                    komenda_dodanie.ExecuteNonQuery();
                }
                using (SqliteCommand komenda_zwracanie = new SqliteCommand("Select last_insert_rowid()", polaczenia_tabela))
                {
                    object? wynik = komenda_zwracanie.ExecuteScalar();
                    int id = Convert.ToInt32(wynik);
                    recenzja.Ustaw_Id(id);
                    return id;
                }
            }
        }

        public bool Usun_Recenzje(Recenzja recenzja)
        {
            using (SqliteConnection polaczenia_tabela = Otworz_Polaczenie())
            {
                int pobrane_id = recenzja.Id;

                using (SqliteCommand komenda_usuwanie = new SqliteCommand("DELETE FROM Recenzje WHERE Id = @Id", polaczenia_tabela))
                {
                    komenda_usuwanie.Parameters.AddWithValue("@Id", pobrane_id);
                    int wynik = komenda_usuwanie.ExecuteNonQuery();
                    if (wynik > 0)
                    {
                        return true;
                    }
                    return false;
                }
            }
        }

        public int Dodaj_Wypozyczenie(Wypozyczenie wypozyczenie)
        {
            using (SqliteConnection polaczenia_tabela = Otworz_Polaczenie())
            {
                using (SqliteCommand komenda_dodanie = new SqliteCommand("INSERT INTO Wypozyczenia (Przedmiot, Znajomy, Data_Wypozyczenia, Termin_Zwrotu, Data_Zwrotu) VALUES (@Przedmiot, @Znajomy, @Data_Wypozyczenia, @Termin_Zwrotu, @Data_Zwrotu)", polaczenia_tabela))
                {
                    komenda_dodanie.Parameters.AddWithValue("@Przedmiot", wypozyczenie.Przedmiot.Id);
                    komenda_dodanie.Parameters.AddWithValue("@Znajomy", wypozyczenie.Znajomy.Id);
                    komenda_dodanie.Parameters.AddWithValue("@Data_Wypozyczenia", wypozyczenie.Data_Wypozyczenia.ToString("O"));
                    komenda_dodanie.Parameters.AddWithValue("@Termin_Zwrotu", wypozyczenie.Termin_Zwrotu.ToString("O"));
                    if (!wypozyczenie.Data_Zwrotu.HasValue)
                    {
                        komenda_dodanie.Parameters.AddWithValue("@Data_Zwrotu", DBNull.Value);
                    }
                    else
                    {
                        komenda_dodanie.Parameters.AddWithValue("@Data_Zwrotu", wypozyczenie.Data_Zwrotu.Value.ToString("O"));
                    }

                    komenda_dodanie.ExecuteNonQuery();
                }
                using (SqliteCommand komenda_zwracanie = new SqliteCommand("Select last_insert_rowid()", polaczenia_tabela))
                {
                    object? wynik = komenda_zwracanie.ExecuteScalar();
                    int id = Convert.ToInt32(wynik);
                    wypozyczenie.Ustaw_Id(id);
                    return id;
                }
            }
        }

        public bool Zwroc_Wypozyczenie(Wypozyczenie wypozyczenie)
        {
            using (SqliteConnection polaczenia_tabela = Otworz_Polaczenie())
            {
                int pobrane_id = wypozyczenie.Id;

                string data_zwrotu = string.Empty;

                if (wypozyczenie.Data_Zwrotu.HasValue)
                {
                    data_zwrotu = wypozyczenie.Data_Zwrotu.Value.ToString("O");
                }

                using (SqliteCommand komenda_usuwanie = new SqliteCommand("UPDATE Wypozyczenia SET Data_Zwrotu = @Data_Zwrotu WHERE Id = @Id", polaczenia_tabela))
                {
                    komenda_usuwanie.Parameters.AddWithValue("@Id", pobrane_id);
                    komenda_usuwanie.Parameters.AddWithValue("@Data_Zwrotu", data_zwrotu);
                    int wynik = komenda_usuwanie.ExecuteNonQuery();
                    if (wynik > 0)
                    {
                        return true;
                    }
                    return false;
                }
            }
        }
    }
}
