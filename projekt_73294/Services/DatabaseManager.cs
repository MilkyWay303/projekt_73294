using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using Microsoft.Data.Sqlite;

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
            return otwarcie;
        }
    }
}
