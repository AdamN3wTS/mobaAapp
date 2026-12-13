<h1 align="center">MobaApp</h1>

<p align="center">
  <a href="https://github.com/AdamN3wTS/mobaAapp/blob/main/docs.md">
    <img src="https://img.shields.io/badge/DOKUMENTACJA-OTW%C3%93RZ-2563eb?style=for-the-badge&logoColor=white" alt="Otwórz dokumentację" height="64">
  </a>
</p>

<p align="center">
  <a href="https://github.com/AdamN3wTS/mobaAapp/blob/main/docs.md"><b>Pełna dokumentacja projektu (docs.md)</b></a>: architektura, model danych, API, crawler, frontend, problemy i rozwiązania.
</p>

---

Aplikacja webowa do analizy gry w *League of Legends* (w stylu op.gg / u.gg). Pomaga graczowi zobaczyć na podstawie statystyk liczbowych, gdzie popełnia błędy, a co robi dobrze: profil i historia meczów, szczegółowa analiza meczu (złoto, obiektywy, mapa zabójstw, porównanie z linii) oraz statystyki i tier lista championów liczone z meczów, które aplikacja sama zbiera.

**Autorzy:** Adam Janus, Aleksander Kunach, Dave Nayar

**Działająca aplikacja:** [https://protective-purpose-production-7d7ceb06.up.railway.app](https://protective-purpose-production-7d7ceb06.up.railway.app)

## Dokumentacja

Pełna dokumentacja projektu (architektura, model danych, API, działanie crawlera, frontend, napotkane problemy) znajduje się w pliku **[docs.md](docs.md)**.

| Interesuje Cię… | Przejdź do |
|---|---|
| Jak uruchomić projekt | [Uruchomienie i konfiguracja](docs.md#3-uruchomienie-i-konfiguracja) |
| Jak zbudowana jest aplikacja | [Architektura](docs.md#2-architektura) |
| Tabele i relacje w bazie | [Model danych](docs.md#4-model-danych-baza) |
| Endpointy REST | [Dokumentacja API](docs.md#7-dokumentacja-api) |
| Jak działa crawler i statystyki | [Backend](docs.md#6-backend--jak-to-działa) |
| Strony i komponenty | [Frontend](docs.md#8-frontend) |
| Z czym mieliśmy kłopoty | [Problemy i rozwiązania](docs.md#9-napotkane-problemy-i-rozwiązania) |

## Stack

- **Backend:** ASP.NET Core (.NET 10), Entity Framework Core, PostgreSQL (Aiven)
- **Frontend:** Next.js 16, React 19, TypeScript, Tailwind CSS 4
- **Dane:** Riot Games API, Data Dragon
- **Hosting:** Railway (backend i frontend)

## Szybki start

Wymagania: .NET SDK 10, Node.js, PostgreSQL oraz klucz [Riot API](https://developer.riotgames.com).

```bash
# Backend (katalog api/) - najpierw utwórz plik .env, patrz docs.md
cd api
dotnet ef database update
dotnet run                 # http://localhost:5074

# Frontend (katalog web/)
cd web
npm install
npm run dev                # http://localhost:3000
```

Minimalny plik `api/.env`:

```env
CONNECTION_STRING=Host=...;Port=5432;Database=...;Username=...;Password=...
RIOT_API_KEY=RGAPI-xxxxxxxx
CLEANER_TIME_MINUTES=60
FRONTEND_ORIGIN=http://localhost:3000
CRAWLER_ENABLED=false
```

Pełna lista zmiennych środowiskowych: [docs.md → Zmienne środowiskowe](docs.md#zmienne-środowiskowe).

## Struktura repozytorium

```
api/    backend (kontrolery, serwisy, crawler, migracje)
web/    frontend (Next.js)
docs.md pełna dokumentacja
```
