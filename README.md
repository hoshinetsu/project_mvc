# Wirtualny dziennik szkolny

Aplikacja internetowa stworzona w ASP.NET Core MVC (.NET 10).

## Wymagania

Do uruchomienia projektu potrzebne są:

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/)
- Git

## Baza danych – PostgreSQL

Baza danych działa w kontenerze Docker i jest zarządzana przez Docker Compose.

### 1. Pobranie projektu

```bash
git clone <ADRES_REPOZYTORIUM>
cd <KATALOG_PROJEKTU>
```

### 2. Konfiguracja zmiennych środowiskowych

W głównym katalogu projektu utwórz plik `.env`.

Wypełnij go własnym hasłem do bazy danych:

```env
DB_PASSWORD=twoje_haslo
```

**Uwaga:** Plik `.env` nie powinien być dodawany do repozytorium Git. Każdy użytkownik tworzy go lokalnie.

### 3. Uruchomienie bazy danych

Upewnij się, że Docker Desktop jest uruchomiony.

W terminalu, w głównym katalogu projektu, wykonaj:

```bash
docker compose up -d
```

Docker automatycznie pobierze obraz PostgreSQL, jeśli nie jest jeszcze dostępny lokalnie, utworzy kontener i uruchomi bazę danych.

### 4. Sprawdzenie statusu

```bash
docker compose ps
```

Aby sprawdzić logi:

```bash
docker compose logs db
```

Baza jest gotowa do pracy, gdy pojawi się komunikat:

```text
database system is ready to accept connections
```

### 5. Dane połączeniowe

| Parametr | Wartość |
|---|---|
| System bazodanowy | PostgreSQL 17 |
| Host | localhost |
| Port | 5432 |
| Nazwa bazy | school_diary |
| Użytkownik | school_admin |
| Hasło | Wartość `DB_PASSWORD` z pliku `.env` |

## Przygotowanie środowiska .NET

Wszystkie poniższe polecenia wykonuj w głównym katalogu projektu, w którym znajduje się plik `.csproj`.

### 1. Przywrócenie pakietów NuGet

```bash
dotnet restore
```

### 2. Przywrócenie lokalnych narzędzi .NET

```bash
dotnet tool restore
```

### 3. Konfiguracja User Secrets

Aplikacja korzysta z User Secrets do przechowywania connection stringa, czyli danych potrzebnych do połączenia z bazą danych.

Ustaw connection string:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=school_diary;Username=school_admin;Password=twoje_haslo"
```

W miejsce `twoje_haslo` wpisz dokładnie to samo hasło, które zostało ustawione w pliku `.env`.

**Uwaga:** Identyfikator User Secrets (`UserSecretsId`) jest zapisany w pliku projektu `.csproj`. Nie trzeba ponownie wykonywać `dotnet user-secrets init` po sklonowaniu repozytorium, jeśli ten identyfikator znajduje się już w projekcie.

### 4. Uruchomienie bazy danych

Jeśli baza nie została jeszcze uruchomiona:

```bash
docker compose up -d
```

### 5. Zastosowanie migracji

Aby utworzyć lub zaktualizować strukturę bazy danych zgodnie z aktualnymi modelami:

```bash
dotnet ef database update
```

### 6. Uruchomienie aplikacji

```bash
dotnet run
```

Aplikacja powinna być dostępna pod adresem wyświetlonym w terminalu.

## Uwierzytelnianie i konta użytkowników

Aplikacja korzysta z **ASP.NET Core Identity** (`ApplicationUser` + `IdentityRole`):

- Konta dostępowe są przechowywane oddzielnie od danych ucznia i powiązane z modelem `Student` opcjonalną relacją **1:1** (`Student.UserId` → `AspNetUsers.Id`, unikalny indeks, `OnDelete: SetNull` — usunięcie konta nie usuwa danych ucznia).
- Logowanie odbywa się za pomocą oddzielnego **loginu** (`UserName`) pod adresem `/Account/Login`. Adresy e-mail pełnią rolę wyłącznie kontaktową i nie muszą być unikalne.
- Dostęp do listy uczniów i operacji CRUD (`/Students`) wymaga zalogowania (`[Authorize]`). Lista uczniów obsługuje paginację (`page`, `pageSize`).

### Konta testowe (środowisko `Development`)

Przy starcie aplikacji w środowisku `Development` (po wcześniejszym wykonaniu `dotnet ef database update`) `IdentitySeeder` automatycznie zakłada role `Admin`, `Teacher`, `Student` oraz poniższe konta testowe:

| Login | Hasło | Rola | Powiązany uczeń |
|---|---|---|---|
| `admin` | `Admin123!` | `Admin` | — |
| `nauczyciel1` | `Nauczyciel123!` | `Teacher` | — |
| `uczen1` | `Uczen123!` | `Student` | Jan Kowalski (`jan.kowalski@szkola.local`) |

## Zatrzymywanie i ponowne uruchamianie bazy danych

Zatrzymanie kontenerów:

```bash
docker compose stop
```

Ponowne uruchomienie:

```bash
docker compose start
```

Zatrzymanie i usunięcie kontenerów:

```bash
docker compose down
```

**Uwaga:** Dane bazy przechowywane są w Docker Volume (`postgres_data`). Usunięcie kontenera nie usuwa tego wolumenu.

Nie używaj `docker compose down -v`, jeśli chcesz zachować dane.

**Ważne:** Zmiana `DB_PASSWORD` w pliku `.env` nie zmienia automatycznie hasła istniejącego użytkownika PostgreSQL. Zmiana ta jest uwzględniana przy inicjalizacji nowej, pustej bazy danych. Jeśli baza już istnieje, hasło użytkownika trzeba zmienić osobno w PostgreSQL.