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
            try
            {
                otwarcie.Open();
                using var pragma = new SqliteCommand("PRAGMA foreign_keys = ON", otwarcie);
                pragma.ExecuteNonQuery();
                return otwarcie;
            }
            catch
            {
                otwarcie.Dispose();
                throw;
            }
        }


        public void Utworz_Tabele()
        {
            using (SqliteConnection polaczenia_tabela = Otworz_Polaczenie())
            {
                using var komenda_media = new SqliteCommand(
                    "CREATE TABLE IF NOT EXISTS MediaItems (Id INTEGER PRIMARY KEY AUTOINCREMENT, Tytul TEXT NOT NULL, Data_Wydania INTEGER NOT NULL, Gatunek TEXT NOT NULL, Opis TEXT, Rodzaj TEXT NOT NULL, Typ TEXT NOT NULL, Rezyser TEXT, Czas_Trwania INTEGER, Studio TEXT, Producent TEXT, Platforma TEXT, Wykonawca TEXT, Album TEXT)", polaczenia_tabela);
                komenda_media.ExecuteNonQuery();

                using var komenda_znajomi = new SqliteCommand(
                    "CREATE TABLE IF NOT EXISTS Znajomi (Id INTEGER PRIMARY KEY AUTOINCREMENT, Imie TEXT NOT NULL, Nazwisko TEXT NOT NULL, Telefon TEXT, Email TEXT)", polaczenia_tabela);
                komenda_znajomi.ExecuteNonQuery();

                using var komenda_recenzje = new SqliteCommand(
                    "CREATE TABLE IF NOT EXISTS Recenzje (Id INTEGER PRIMARY KEY AUTOINCREMENT, Tresc TEXT, Data_Wystawienia TEXT NOT NULL, Ocena INTEGER NOT NULL, Przedmiot INTEGER NOT NULL REFERENCES MediaItems(Id))", polaczenia_tabela);
                komenda_recenzje.ExecuteNonQuery();

                using var komenda_wypozyczenia = new SqliteCommand(
                    "CREATE TABLE IF NOT EXISTS Wypozyczenia (Id INTEGER PRIMARY KEY AUTOINCREMENT, Przedmiot INTEGER NOT NULL REFERENCES MediaItems(Id), Znajomy INTEGER NOT NULL REFERENCES Znajomi(Id), Data_Wypozyczenia TEXT NOT NULL, Termin_Zwrotu TEXT NOT NULL, Data_Zwrotu TEXT NULL)", polaczenia_tabela);
                komenda_wypozyczenia.ExecuteNonQuery();
            }
        }

        public int Dodaj_MediaItem(MediaItem przedmiot)
        {
            using (SqliteConnection polaczenia_tabela = Otworz_Polaczenie())
            {
                using (SqliteCommand komenda_dodanie = new SqliteCommand("INSERT INTO MediaItems (Tytul, Data_Wydania, Gatunek, Opis, Rodzaj, Typ, Rezyser, Czas_Trwania, Studio, Producent, Platforma, Wykonawca, Album) VALUES (@Tytul, @Data_Wydania, @Gatunek, @Opis, @Rodzaj, @Typ, @Rezyser, @Czas_Trwania, @Studio, @Producent, @Platforma, @Wykonawca, @Album)", polaczenia_tabela))
                {
                    komenda_dodanie.Parameters.AddWithValue("@Tytul", przedmiot.Tytul);
                    komenda_dodanie.Parameters.AddWithValue("@Data_Wydania", przedmiot.Data_Wydania);
                    komenda_dodanie.Parameters.AddWithValue("@Gatunek", przedmiot.Gatunek);
                    if (przedmiot.Opis == null)
                    {
                        komenda_dodanie.Parameters.AddWithValue("@Opis", DBNull.Value);
                    }
                    else
                    {
                        komenda_dodanie.Parameters.AddWithValue("@Opis", przedmiot.Opis);
                    }
                    komenda_dodanie.Parameters.AddWithValue("@Rodzaj", przedmiot.Rodzaj.ToString());
                    string typ;
                    if (przedmiot is Film film)
                    {
                        typ = "Film";
                        komenda_dodanie.Parameters.AddWithValue("@Rezyser", film.Rezyser);
                        komenda_dodanie.Parameters.AddWithValue("@Czas_Trwania", film.Czas_Trwania);
                        if (film.Studio == null)
                        {
                            komenda_dodanie.Parameters.AddWithValue("@Studio", DBNull.Value);
                        }
                        else
                        {
                            komenda_dodanie.Parameters.AddWithValue("@Studio", film.Studio);
                        }
                        komenda_dodanie.Parameters.AddWithValue("@Producent", DBNull.Value);
                        komenda_dodanie.Parameters.AddWithValue("@Platforma", DBNull.Value);
                        komenda_dodanie.Parameters.AddWithValue("@Wykonawca", DBNull.Value);
                        komenda_dodanie.Parameters.AddWithValue("@Album", DBNull.Value);
                    }
                    else if (przedmiot is Gra gra)
                    {
                        typ = "Gra";
                        komenda_dodanie.Parameters.AddWithValue("@Rezyser", DBNull.Value);
                        komenda_dodanie.Parameters.AddWithValue("@Czas_Trwania", DBNull.Value);
                        komenda_dodanie.Parameters.AddWithValue("@Studio", DBNull.Value);
                        komenda_dodanie.Parameters.AddWithValue("@Producent", gra.Producent);
                        komenda_dodanie.Parameters.AddWithValue("@Platforma", gra.Platforma);
                        komenda_dodanie.Parameters.AddWithValue("@Wykonawca", DBNull.Value);
                        komenda_dodanie.Parameters.AddWithValue("@Album", DBNull.Value);
                    }
                    else if (przedmiot is Muzyka muzyka)
                    {
                        typ = "Muzyka";
                        komenda_dodanie.Parameters.AddWithValue("@Rezyser", DBNull.Value);
                        komenda_dodanie.Parameters.AddWithValue("@Czas_Trwania", muzyka.Czas_Trwania);
                        komenda_dodanie.Parameters.AddWithValue("@Studio", DBNull.Value);
                        komenda_dodanie.Parameters.AddWithValue("@Producent", DBNull.Value);
                        komenda_dodanie.Parameters.AddWithValue("@Platforma", DBNull.Value);
                        komenda_dodanie.Parameters.AddWithValue("@Wykonawca", muzyka.Wykonawca);
                        if (muzyka.Album == null)
                        {
                            komenda_dodanie.Parameters.AddWithValue("@Album", DBNull.Value);
                        }
                        else
                        {
                            komenda_dodanie.Parameters.AddWithValue("@Album", muzyka.Album);
                        }
                    }
                    else
                    {
                        throw new ArgumentException("Wytąpił Błąd");
                    }
                    komenda_dodanie.Parameters.AddWithValue("@Typ", typ);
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
                    komenda_dodanie.Parameters.AddWithValue("@Telefon", (object?)znajomy.Telefon ?? DBNull.Value);
                    komenda_dodanie.Parameters.AddWithValue("@Email", (object?)znajomy.Email ?? DBNull.Value);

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
                    komenda_dodanie.Parameters.AddWithValue("@Tresc", (object?)recenzja.Tresc ?? DBNull.Value);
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


        public bool Zwroc_Wypozyczenie(Wypozyczenie wypozyczenie, DateTime data_zwrotu)
        {
            using (SqliteConnection polaczenia_tabela = Otworz_Polaczenie())
            {
                int pobrane_id = wypozyczenie.Id;
                string data = data_zwrotu.ToString("O");

                using (SqliteCommand komenda = new SqliteCommand(
                    "UPDATE Wypozyczenia SET Data_Zwrotu = @Data_Zwrotu WHERE Id = @Id",
                    polaczenia_tabela))
                {
                    komenda.Parameters.AddWithValue("@Id", pobrane_id);
                    komenda.Parameters.AddWithValue("@Data_Zwrotu", data);

                    int wynik = komenda.ExecuteNonQuery();

                    if (wynik > 0)
                        return true;

                    return false;
                }
            }
        }


        public List<MediaItem> Pobierz_MediaItems()
        {
            List<MediaItem> lista_przedmiotow = new List<MediaItem>();
            using (SqliteConnection polaczenia_tabela = Otworz_Polaczenie())
            {
                using (SqliteCommand komenda = new SqliteCommand("SELECT * FROM MediaItems", polaczenia_tabela))
                {
                    using (SqliteDataReader czytnik = komenda.ExecuteReader())
                    {
                        while (czytnik.Read())
                        {
                            int id = Convert.ToInt32(czytnik["Id"]);
                            string tytul = Convert.ToString(czytnik["Tytul"])!;
                            int data_wydania = Convert.ToInt32(czytnik["Data_Wydania"]);
                            string gatunek = Convert.ToString(czytnik["Gatunek"])!;
                            string? opis = czytnik["Opis"] == DBNull.Value ? null : Convert.ToString(czytnik["Opis"]);
                            Format rodzaj = Enum.Parse<Format>(Convert.ToString(czytnik["Rodzaj"])!);
                            string typ = Convert.ToString(czytnik["Typ"])!;

                            MediaItem przedmiot;

                            if (typ == "Film")
                            {
                                string rezyser = Convert.ToString(czytnik["Rezyser"])!;
                                int czas_trwania = Convert.ToInt32(czytnik["Czas_Trwania"]);
                                string? studio = czytnik["Studio"] == DBNull.Value ? null : Convert.ToString(czytnik["Studio"]);
                                przedmiot = new Film(tytul, data_wydania, gatunek, opis, rodzaj, rezyser, czas_trwania, studio);
                            }
                            else if (typ == "Gra")
                            {
                                string producent = Convert.ToString(czytnik["Producent"])!;
                                string platforma = Convert.ToString(czytnik["Platforma"])!;
                                przedmiot = new Gra(tytul, data_wydania, gatunek, opis, rodzaj, producent, platforma);
                            }
                            else if (typ == "Muzyka")
                            {
                                string wykonawca = Convert.ToString(czytnik["Wykonawca"])!;
                                int czas_trwania = Convert.ToInt32(czytnik["Czas_Trwania"]);
                                string? album = czytnik["Album"] == DBNull.Value ? null : Convert.ToString(czytnik["Album"]);
                                przedmiot = new Muzyka(tytul, data_wydania, gatunek, opis, rodzaj, wykonawca, czas_trwania, album);
                            }
                            else
                            {
                                throw new InvalidOperationException("Nieznany typ przedmiotu w bazie danych.");
                            }

                            przedmiot.Ustaw_Id(id);
                            lista_przedmiotow.Add(przedmiot);
                        }
                    }
                }
            }
            return lista_przedmiotow;
        }

        public List<Znajomy> Pobierz_Znajomych()
        {
            List<Znajomy> lista_znajomych = new List<Znajomy>();

            using (SqliteConnection polaczenia_tabela = Otworz_Polaczenie())
            {
                using (SqliteCommand komenda = new SqliteCommand(
                    "SELECT * FROM Znajomi", polaczenia_tabela))
                {
                    using (SqliteDataReader czytnik = komenda.ExecuteReader())
                    {
                        while (czytnik.Read())
                        {
                            int id = Convert.ToInt32(czytnik["Id"]);
                            string imie = Convert.ToString(czytnik["Imie"])!;
                            string nazwisko = Convert.ToString(czytnik["Nazwisko"])!;

                            string? telefon = null;
                            if (czytnik["Telefon"] != DBNull.Value)
                            {
                                telefon = Convert.ToString(czytnik["Telefon"]);
                            }
                            string? email = null;
                            if (czytnik["Email"] != DBNull.Value)
                            {
                                email = Convert.ToString(czytnik["Email"]);
                            }
                            Znajomy znajomy = new Znajomy(imie, nazwisko, telefon, email);
                            znajomy.Ustaw_Id(id);
                            lista_znajomych.Add(znajomy);
                        }
                    }
                }
            }
            return lista_znajomych;
        }



        public List<Recenzja> Pobierz_Recenzje(List<MediaItem> lista_przedmiotow)
        {
            List<Recenzja> lista_recenzji = new List<Recenzja>();

            using (SqliteConnection polaczenia_tabela = Otworz_Polaczenie())
            {
                using (SqliteCommand komenda = new SqliteCommand(
                    "SELECT * FROM Recenzje", polaczenia_tabela))
                {
                    using (SqliteDataReader czytnik = komenda.ExecuteReader())
                    {
                        while (czytnik.Read())
                        {
                            int id = Convert.ToInt32(czytnik["Id"]);
                            string? tresc = czytnik["Tresc"] == DBNull.Value ? null : Convert.ToString(czytnik["Tresc"]);
                            DateTime data_wystawienia = DateTime.Parse(Convert.ToString(czytnik["Data_Wystawienia"])!);
                            int ocena = Convert.ToInt32(czytnik["Ocena"]);
                            int przedmiot_id = Convert.ToInt32(czytnik["Przedmiot"]);

                            MediaItem? przedmiot = lista_przedmiotow.FirstOrDefault(item => item.Id == przedmiot_id);

                            if (przedmiot == null)
                            {
                                throw new InvalidOperationException("Nie znaleziono przedmiotu przypisanego do recenzji.");
                            }

                            Recenzja recenzja = new Recenzja(ocena, tresc, data_wystawienia, przedmiot);
                            recenzja.Ustaw_Id(id);

                            lista_recenzji.Add(recenzja);
                        }
                    }
                }
            }

            return lista_recenzji;
        }


        public List<Wypozyczenie> Pobierz_Wypozyczenia(List<MediaItem> lista_przedmiotow, List<Znajomy> lista_znajomych)
        {
            List<Wypozyczenie> lista_wypozyczen = new List<Wypozyczenie>();

            using (SqliteConnection polaczenia_tabela = Otworz_Polaczenie())
            {
                using (SqliteCommand komenda = new SqliteCommand(
                    "SELECT * FROM Wypozyczenia", polaczenia_tabela))
                {
                    using (SqliteDataReader czytnik = komenda.ExecuteReader())
                    {
                        while (czytnik.Read())
                        {
                            int id = Convert.ToInt32(czytnik["Id"]);
                            int przedmiot_id = Convert.ToInt32(czytnik["Przedmiot"]);
                            int znajomy_id = Convert.ToInt32(czytnik["Znajomy"]);

                            DateTime data_wypozyczenia = DateTime.Parse(Convert.ToString(czytnik["Data_Wypozyczenia"])!);
                            DateTime termin_zwrotu = DateTime.Parse(Convert.ToString(czytnik["Termin_Zwrotu"])!);

                            DateTime? data_zwrotu = null;

                            if (czytnik["Data_Zwrotu"] != DBNull.Value)
                            {
                                data_zwrotu = DateTime.Parse(Convert.ToString(czytnik["Data_Zwrotu"])!);
                            }

                            MediaItem? przedmiot = lista_przedmiotow.FirstOrDefault(item => item.Id == przedmiot_id);
                            Znajomy? znajomy = lista_znajomych.FirstOrDefault(item => item.Id == znajomy_id);

                            if (przedmiot == null || znajomy == null)
                            {
                                throw new InvalidOperationException("Nie znaleziono przedmiotu lub znajomego przypisanego do wypożyczenia.");
                            }

                            Wypozyczenie wypozyczenie = new Wypozyczenie(przedmiot, znajomy, data_wypozyczenia, termin_zwrotu);

                            if (data_zwrotu.HasValue)
                            {
                                wypozyczenie.Oznacz_Jako_Zwrocone(data_zwrotu.Value);
                            }

                            wypozyczenie.Ustaw_Id(id);
                            lista_wypozyczen.Add(wypozyczenie);
                        }
                    }
                }
            }

            return lista_wypozyczen;
        }

        public bool Aktualizuj_Przedmiot(MediaItem przedmiot)
        {
            using (SqliteConnection polaczenia_tabela = Otworz_Polaczenie())
            {
                using (SqliteCommand komenda = new SqliteCommand(
                    "UPDATE MediaItems SET Tytul = @Tytul, Data_Wydania = @Data_Wydania, Gatunek = @Gatunek, Opis = @Opis, Rodzaj = @Rodzaj, Typ = @Typ, Rezyser = @Rezyser, Czas_Trwania = @Czas_Trwania, Studio = @Studio, Producent = @Producent, Platforma = @Platforma, Wykonawca = @Wykonawca, Album = @Album WHERE Id = @Id",
                    polaczenia_tabela))
                {
                    komenda.Parameters.AddWithValue("@Id", przedmiot.Id);
                    komenda.Parameters.AddWithValue("@Tytul", przedmiot.Tytul);
                    komenda.Parameters.AddWithValue("@Data_Wydania", przedmiot.Data_Wydania);
                    komenda.Parameters.AddWithValue("@Gatunek", przedmiot.Gatunek);
                    komenda.Parameters.AddWithValue("@Opis", (object?)przedmiot.Opis ?? DBNull.Value);
                    komenda.Parameters.AddWithValue("@Rodzaj", przedmiot.Rodzaj.ToString());

                    string typ;
                    if (przedmiot is Film film)
                    {
                        typ = "Film";
                        komenda.Parameters.AddWithValue("@Rezyser", film.Rezyser);
                        komenda.Parameters.AddWithValue("@Czas_Trwania", film.Czas_Trwania);
                        komenda.Parameters.AddWithValue("@Studio", (object?)film.Studio ?? DBNull.Value);
                        komenda.Parameters.AddWithValue("@Producent", DBNull.Value);
                        komenda.Parameters.AddWithValue("@Platforma", DBNull.Value);
                        komenda.Parameters.AddWithValue("@Wykonawca", DBNull.Value);
                        komenda.Parameters.AddWithValue("@Album", DBNull.Value);
                    }
                    else if (przedmiot is Gra gra)
                    {
                        typ = "Gra";
                        komenda.Parameters.AddWithValue("@Rezyser", DBNull.Value);
                        komenda.Parameters.AddWithValue("@Czas_Trwania", DBNull.Value);
                        komenda.Parameters.AddWithValue("@Studio", DBNull.Value);
                        komenda.Parameters.AddWithValue("@Producent", gra.Producent);
                        komenda.Parameters.AddWithValue("@Platforma", gra.Platforma);
                        komenda.Parameters.AddWithValue("@Wykonawca", DBNull.Value);
                        komenda.Parameters.AddWithValue("@Album", DBNull.Value);
                    }
                    else if (przedmiot is Muzyka muzyka)
                    {
                        typ = "Muzyka";
                        komenda.Parameters.AddWithValue("@Rezyser", DBNull.Value);
                        komenda.Parameters.AddWithValue("@Czas_Trwania", muzyka.Czas_Trwania);
                        komenda.Parameters.AddWithValue("@Studio", DBNull.Value);
                        komenda.Parameters.AddWithValue("@Producent", DBNull.Value);
                        komenda.Parameters.AddWithValue("@Platforma", DBNull.Value);
                        komenda.Parameters.AddWithValue("@Wykonawca", muzyka.Wykonawca);
                        komenda.Parameters.AddWithValue("@Album", (object?)muzyka.Album ?? DBNull.Value);
                    }
                    else
                    {
                        throw new ArgumentException("Wystąpił Błąd");
                    }

                    komenda.Parameters.AddWithValue("@Typ", typ);

                    int wynik = komenda.ExecuteNonQuery();
                    return wynik > 0;
                }
            }
        }

        public bool Aktualizuj_Znajomego(Znajomy znajomy)
        {
            using (SqliteConnection polaczenia_tabela = Otworz_Polaczenie())
            {
                using (SqliteCommand komenda = new SqliteCommand(
                    "UPDATE Znajomi SET Imie = @Imie, Nazwisko = @Nazwisko, Telefon = @Telefon, Email = @Email WHERE Id = @Id",
                    polaczenia_tabela))
                {
                    komenda.Parameters.AddWithValue("@Id", znajomy.Id);
                    komenda.Parameters.AddWithValue("@Imie", znajomy.Imie);
                    komenda.Parameters.AddWithValue("@Nazwisko", znajomy.Nazwisko);
                    komenda.Parameters.AddWithValue("@Telefon", (object?)znajomy.Telefon ?? DBNull.Value);
                    komenda.Parameters.AddWithValue("@Email", (object?)znajomy.Email ?? DBNull.Value);

                    int wynik = komenda.ExecuteNonQuery();
                    return wynik > 0;
                }
            }
        }

        public bool Aktualizuj_Recenzje(Recenzja recenzja)
        {
            using (SqliteConnection polaczenia_tabela = Otworz_Polaczenie())
            {
                using (SqliteCommand komenda = new SqliteCommand(
                    "UPDATE Recenzje SET Tresc = @Tresc, Data_Wystawienia = @Data_Wystawienia, Ocena = @Ocena, Przedmiot = @Przedmiot WHERE Id = @Id",
                    polaczenia_tabela))
                {
                    komenda.Parameters.AddWithValue("@Id", recenzja.Id);
                    komenda.Parameters.AddWithValue("@Tresc", (object?)recenzja.Tresc ?? DBNull.Value);
                    komenda.Parameters.AddWithValue("@Data_Wystawienia", recenzja.Data_Wystawienia.ToString("O"));
                    komenda.Parameters.AddWithValue("@Ocena", recenzja.Ocena);
                    komenda.Parameters.AddWithValue("@Przedmiot", recenzja.Przedmiot.Id);

                    int wynik = komenda.ExecuteNonQuery();
                    return wynik > 0;
                }
            }
        }
    }
}
