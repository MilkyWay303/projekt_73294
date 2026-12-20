# MediaCollection

![C#](https://img.shields.io/badge/C%23-.NET_10-512BD4?style=flat-square&logo=dotnet&logoColor=white)
![WPF](https://img.shields.io/badge/UI-WPF-0078D4?style=flat-square&logo=windows&logoColor=white)
![SQLite](https://img.shields.io/badge/DB-SQLite-003B57?style=flat-square&logo=sqlite&logoColor=white)
![Platform](https://img.shields.io/badge/Platform-Windows-0078D6?style=flat-square&logo=windows&logoColor=white)

Lokalna aplikacja desktopowa (WPF, .NET 10) do zarządzania prywatną kolekcją **filmów, utworów muzycznych i gier**. Łączy katalogowanie zbiorów, własne recenzje, bazę kontaktów oraz ewidencję fizycznych wypożyczeń znajomym — w całości offline, bez konfiguracji zewnętrznego serwera.

---

## Funkcjonalności

* **Kolekcja** — przeglądanie zbioru z 5 licznikami kategorii, wyszukiwanie po tytule, filtrowanie po typie, panel szczegółów zależny od rodzaju medium, dodawanie i edycja (dynamiczny formularz bez zmiany typu bazowego), wykrywanie duplikatów oraz usuwanie z potwierdzeniem.
* **Znajomi** — pełny CRUD kontaktów, wyszukiwanie po imieniu lub nazwisku, walidacja 9-cyfrowego numeru telefonu, sprawdzanie unikalności przy dodawaniu oraz podgląd liczby aktywnych wypożyczeń.
* **Wypożyczenia** — rejestrowanie wypożyczeń wyłącznie dla dostępnych nośników w formacie `Format.Fizyczne`, oznaczanie zwrotów z bieżącą datą oraz ochrona spójności historii (blokada usuwania rekordów z powiązanymi wypożyczeniami lub recenzjami).
* **Recenzje** — dodawanie, edycja i usuwanie ocen w skali **1–10** z wymaganą treścią.
* **Interfejs i stabilność** — ciemny motyw, niestandardowe okna komunikatów i potwierdzeń (`KomunikatWindow`), automatyczne tworzenie bazy przy starcie, obsługa błędów uruchamiania oraz cofanie zmian w pamięci przy niepowodzeniu zapisu do SQLite.

---

## Technologie

| Warstwa / narzędzie | Zastosowanie |
| :--- | :--- |
| **C# / .NET 10** (`net10.0-windows`) | Logika aplikacji i warstwa danych |
| **WPF (XAML)** | Interfejs graficzny z ciemnym motywem i oknami modalnymi |
| **SQLite** + **Microsoft.Data.Sqlite `11.0.0`** | Lokalna baza danych i parametryzowane zapytania SQL |
| **Git / GitHub** | Kontrola wersji kodu źródłowego |

---

## Architektura i OOP

Projekt (`projekt_73294`) obejmuje **17 klas** oraz typ wyliczeniowy `Format` (`Fizyczne`, `Cyfrowe`), podzielonych na trzy warstwy:

```text
projekt_73294
├── Models/       # MediaItem (abstrakcyjna), Film, Muzyka, Gra,
│                 # MediaCollection, Znajomy, Recenzja, Wypozyczenie, Format
├── Services/     # DatabaseManager, MediaManagerService
└── UI / WPF/     # App, MainWindow, DodajPrzedmiotWindow, DodajZnajomegoWindow,
                  # DodajRecenzjeWindow, DodajWypozyczenieWindow, KomunikatWindow
```

Aplikacja realizuje w praktyce wszystkie cztery paradygmaty programowania obiektowego: **hermetyzację** (prywatne listy jako `IReadOnlyList<T>`, `Id` z `private set`, walidacja zakresu ocen i dat), **abstrakcję** (`MediaItem`), **dziedziczenie** (`Film`, `Muzyka`, `Gra`) oraz **polimorfizm** (przesłonięte metody `Wyswietl_Szczegoly()` i `Pobierz_Szczegoly()` używane w panelu szczegółów).

---

## Baza danych

Dane zapisywane są lokalnie w pliku **`MediaCollection.db`** (tworzonym automatycznie w katalogu uruchomieniowym aplikacji). Połączenia aktywują **`PRAGMA foreign_keys = ON`**, korzystają z bloków `using`, dat w formacie ISO 8601 (`"O"`) oraz wyłącznie zapytań parametryzowanych.

* **`MediaItems`** — tabela przechowująca filmy, muzykę i gry (strategia *Table Per Hierarchy* z kolumną dyskryminatora `Typ`).
* **`Znajomi`** — imię, nazwisko oraz opcjonalny telefon i e-mail.
* **`Recenzje`** — treść, data wystawienia, ocena (`NOT NULL`) oraz klucz obcy do `MediaItems`.
* **`Wypozyczenia`** — klucze obce do `MediaItems` i `Znajomi`, daty wypożyczenia, terminu zwrotu oraz opcjonalna data zwrotu (`NULL` = aktywne wypożyczenie).

---

## Uruchomienie

### Wymagania
* System **Windows**
* **.NET 10 SDK**

### Kroki
```bash
git clone https://github.com/MilkyWay303/projekt_73294.git
cd projekt_73294
dotnet build
dotnet run
```

> Przy pierwszym uruchomieniu plik `MediaCollection.db` wraz ze strukturą tabel utworzy się automatycznie.

---


## Planowane usprawnienia

* Ujednolicenie walidacji i etykiet w trybie edycji (m.in. blokada zmiany przedmiotu w edytowanej recenzji, kontrola duplikatów przy edycji oraz zmiana nagłówków i przycisków w XAML dla trybu edycji).
* Archiwizacja rekordów (*soft delete*) zamiast blokowania usuwania po zakończeniu wypożyczeń.
* Eksport/import kolekcji (CSV/JSON), automatyczne kopie zapasowe bazy oraz filtrowanie wypożyczeń po statusie.
* Testy jednostkowe dla klas `MediaCollection` i `MediaManagerService`.

---
