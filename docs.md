# MobaApp – dokumentacja projektu

**Autorzy:** Adam Janus, Aleksander Kunach, Dave Nayar

**Działająca aplikacja:** [https://protective-purpose-production-7d7ceb06.up.railway.app](https://protective-purpose-production-7d7ceb06.up.railway.app)

## Spis treści

1. [Opis i cel projektu](#1-opis-i-cel-projektu)
2. [Architektura](#2-architektura)
3. [Uruchomienie i konfiguracja](#3-uruchomienie-i-konfiguracja)
4. [Model danych (baza)](#4-model-danych-baza)
5. [Modele DTO](#5-modele-dto)
6. [Backend – jak to działa](#6-backend--jak-to-działa)
7. [Dokumentacja API](#7-dokumentacja-api)
8. [Frontend](#8-frontend)
9. [Napotkane problemy i rozwiązania](#9-napotkane-problemy-i-rozwiązania)
10. [Ograniczenia](#10-ograniczenia)
11. [Narzędzia i technologie](#11-narzędzia-i-technologie)
12. [Nasze „przygody”](#12-nasze-przygody-czyli-jak-to-naprawdę-szło)
13. [Dynamiczna analiza oprogramowania](#13-dynamiczna-analiza-oprogramowania)

---

## 1. Opis i cel projektu

MobaApp to praktyczna aplikacja webowa do analizy gry w *League of Legends*, wzorowana na serwisach op.gg i u.gg. Jej celem jest pomoc graczowi w analizie własnej rozgrywki: pokazanie, **gdzie popełnia błędy i co robi dobrze, na podstawie statystyk liczbowych**.

Aplikacja oferuje:

- **Wyszukiwanie gracza** po Riot ID (`Nick#TAG`) z podpowiedziami, losowanie gracza i listę ostatnio oglądanych profili.
- **Profil gracza**: poziom, rangi (Solo/Duo i Flex), historia meczów ze stronicowaniem.
- **Szczegóły meczu**: tabela wyników obu drużyn, porównanie z przeciwnikiem z linii, wykres różnicy złota, oś obiektywów, mapa zabójstw na minimapie, wykrywane walki drużynowe, skille, kolejność zakupów oraz rozbicie źródeł złota.
- **Statystyki championów** (winrate, pickrate, banrate, runy, odłamki, spelle, itemy, kolejność skilli, kolejność budowania itemów) z podziałem na pozycje oraz trendem winrate w czasie.
- **Tier listę** championów z automatycznym przydziałem do tierów S+…D.

Statystyki championów nie pochodzą z gotowego źródła. Aplikacja **sama zbiera mecze rankingowe** z Riot API w tle (crawler) i sama je przelicza.

**Stack technologiczny**

| Warstwa | Technologie |
|---|---|
| Backend (`api/`) | C#, ASP.NET Core (.NET 10), Entity Framework Core 10, Npgsql |
| Baza danych | PostgreSQL (Aiven) |
| Frontend (`web/`) | Next.js 16, React 19, TypeScript, Tailwind CSS 4 |
| Dane zewnętrzne | Riot Games API (konta, rangi, mecze, timeline), Data Dragon (ikony, nazwy itemów, run i spelli), Community Dragon (ikony obiektywów) |
| Hosting | Railway (backend i frontend), automatyczne wdrożenie po `git push` |

---

## 2. Architektura

```mermaid
flowchart LR
    Riot[(Riot Games API)]
    DD[(Data Dragon)]

    subgraph Backend [Backend - ASP.NET Core na Railway]
        direction TB
        RC[RiotClient + RiotRateLimiter]
        CR[Crawler]
        ST[StatsBcg - przeliczanie statystyk]
        CL[DatabaseCleaner]
        API[Kontrolery REST]
    end

    DB[(PostgreSQL - Aiven)]
    FE[Frontend - Next.js na Railway]
    U((Uzytkownik))

    CR -->|zapytania w tle| RC
    API -->|zapytania uzytkownika| RC
    RC <--> Riot
    CR -->|zapis meczow| DB
    ST -->|odczyt meczow, zapis snapshotow| DB
    CL -->|kasowanie starych patchy| DB
    API <--> DB
    FE <-->|JSON| API
    FE --> DD
    U <--> FE
```

Aplikacja ma dwa tryby pracy backendu, które współdzielą jedną bazę i jeden klient Riot:

1. **Procesy w tle** (`BackgroundService`): crawler zbiera mecze, `StatsBcg` przelicza statystyki, `DatabaseCleaner` usuwa dane ze starych patchy.
2. **Zapytania użytkownika**: kontrolery odpowiadają na żądania frontendu. Brakujące dane (np. mecz, którego jeszcze nie ma w bazie) pobierają „w locie” z Riot API i zapisują do bazy jako cache.

**Struktura repozytorium**

```
mobaAapp/
├── api/                 backend (ASP.NET Core)
│   ├── Client/          RiotClient, RiotRateLimiter
│   ├── Controllers/     endpointy REST
│   ├── Crawler/         BackgroundService zbierający mecze
│   ├── Stats/           BackgroundService przeliczający statystyki
│   ├── DatabaseCleaner/ BackgroundService czyszczący bazę
│   ├── Services/        logika biznesowa (IServices/ – interfejsy)
│   ├── DbServices/      zapytania do bazy (IDbServices/ – interfejsy)
│   ├── DbModels/        encje bazy danych
│   ├── Models/, DTO/    modele danych (Riot i odpowiedzi API)
│   ├── Helpers/         mapowanie meczów, heurystyki, funkcje pomocnicze
│   ├── Data/            AppDbContext
│   └── Migrations/      migracje EF Core
├── web/                 frontend (Next.js)
│   ├── app/             strony (App Router)
│   ├── components/      komponenty React
│   ├── lib/             komunikacja z API, Data Dragon, narzędzia
│   └── types/           typy TypeScript
├── docs.md              ta dokumentacja
└── README.md
```

Backend jest podzielony warstwowo: **Controller → Service → DbService → AppDbContext**. Każda warstwa ma interfejs (`IServices`, `IDbServices`) rejestrowany w kontenerze DI w `Program.cs`.

---

## 3. Uruchomienie i konfiguracja

### Wymagania

- .NET SDK 10
- Node.js (zgodny z Next.js 16) i npm
- PostgreSQL (lokalnie lub zdalnie)
- Klucz Riot API (<https://developer.riotgames.com>)

### Backend
 
W katalogu `api/` należy utworzyć plik `.env` (jest w `.gitignore`):

```env
CONNECTION_STRING=Host=...;Port=5432;Database=...;Username=...;Password=...;SSL Mode=Require
RIOT_API_KEY=RGAPI-xxxxxxxx
FRONTEND_ORIGIN=http://localhost:3000
CRAWLER_ENABLED=true
CRAWL_TIME_MINUTES=10
STATS_TIME_MINUTES=30
CLEANER_TIME_MINUTES=60
MATCH_LIMIT=75000
```

Następnie:

```bash
cd api
dotnet ef database update     # zastosowanie migracji
dotnet run                    # http://localhost:5074
```

Przy starcie aplikacja ładuje `.env` (biblioteka DotNetEnv) i, jeśli tabela `knownPlayers` jest pusta, jednorazowo wypełnia ją z istniejących meczów.

### Zmienne środowiskowe

| Zmienna | Wymagana | Domyślnie | Opis |
|---|---|---|---|
| `CONNECTION_STRING` | tak | – | Connection string do PostgreSQL. Bez niej aplikacja się nie uruchomi. |
| `RIOT_API_KEY` | tak | – | Klucz Riot API wysyłany w nagłówku `X-Riot-Token`. |
| `CLEANER_TIME_MINUTES` | tak | – | Co ile minut `DatabaseCleaner` usuwa mecze ze starych patchy. |
| `FRONTEND_ORIGIN` | na produkcji | `http://localhost:3000` | Adres frontu dopuszczony przez CORS. Kilka adresów rozdziela się przecinkiem, bez ukośnika na końcu (np. `https://front.up.railway.app,http://localhost:3000`). |
| `CRAWLER_ENABLED` | nie | `false` | `true` włącza crawler i przeliczanie statystyk. |
| `CRAWL_TIME_MINUTES` | nie | `10` | Przerwa między turami crawlera. |
| `STATS_TIME_MINUTES` | przy crawlerze | – | Co ile minut przeliczać statystyki. |
| `MATCH_LIMIT` | przy crawlerze | `75000` (crawler) | Docelowa maksymalna liczba meczów z crawlera w jednym patchu. Służy jako ochrona rozmiaru bazy. |
| `CRAWL_CURVE_DAYS` | nie | `2.5` (u nas `4`) | Stała czasowa τ krzywej zbierania meczów (patrz 6.2.1). |
| `CRAWL_MAX_PER_RUN` | nie | `300` | Maksymalna liczba meczów pobieranych w jednej turze. |
| `MAX_CRAWL_PLAYERS` | nie | `5000` | Maksymalny rozmiar puli graczy do crawlowania. |
| `RIOT_RATE_PER_SECOND` | nie | `20` | Limit Riot API na sekundę (klucz developerski). |
| `RIOT_RATE_PER_2MIN` | nie | `100` | Limit Riot API na 2 minuty (klucz developerski). |
| `CRAWLER_RATE_SHARE` | nie | `0.7` | Jaką część limitu może zużywać ruch w tle (0.1–1.0). |

### Frontend

```bash
cd web
npm install
npm run dev       # http://localhost:3000
```

Adres API jest ustawiony w `web/lib/api.ts` (stała `url`).

**CORS.** Backend przyjmuje zapytania z przeglądarki tylko z adresów wymienionych w zmiennej `FRONTEND_ORIGIN` (patrz tabela wyżej). Na produkcji należy w niej podać adres frontu na Railway, np. `FRONTEND_ORIGIN=https://nazwa-frontu.up.railway.app`. Można podać kilka adresów rozdzielonych przecinkiem. Bez tej zmiennej dozwolony jest tylko `http://localhost:3000`, czyli lokalny front.

### Wdrożenie

Backend i frontend są hostowane na **Railway** jako osobne usługi. Działającą aplikację można otworzyć pod adresem [https://protective-purpose-production-7d7ceb06.up.railway.app](https://protective-purpose-production-7d7ceb06.up.railway.app). Wdrożenie następuje automatycznie po wypchnięciu zmian do repozytorium (`git push`). Baza danych działa na **Aiven**.

---

## 4. Model danych (baza)

Baza jest tworzona metodą *code-first* (EF Core, migracje w `api/Migrations/`). Encje leżą w `api/DbModels/`, a kontekst w `api/Data/AppDbContext.cs`.

### 4.1. Diagram relacji

```mermaid
erDiagram
    Match ||--o{ MatchParticipant : "ma 10"
    Match ||--o{ MatchBan : "ma"
    Match ||--o{ MatchTeam : "ma 2"
    Match ||--o{ MatchObjectiveEvent : "ma"
    Match ||--o{ MatchKillEvent : "ma"
    MatchParticipant ||--o{ ParticipantRunes : "ma 6-8"
    MatchParticipant ||--o{ ParticipantItemPurchase : "ma"
    MatchParticipant ||--o{ ParticipantFrame : "ma co minute"

    ChampionStatsInfo ||--o{ ChampionStatsSpells : "ma"
    ChampionStatsInfo ||--o{ ChampionStatsItems : "ma"
    ChampionStatsInfo ||--o{ ChampionStatsRunePage : "ma"
    ChampionStatsInfo ||--o{ ChampionStatsRune : "ma"
    ChampionStatsInfo ||--o{ ChampionStatsShard : "ma"
    ChampionStatsInfo ||--o{ ChampionStatsSkillOrder : "ma"
    ChampionStatsInfo ||--o{ ChampionStatsBuildOrder : "ma"

    CrawlPlayer
    KnownPlayer
```

Wszystkie relacje meczu mają ustawione **usuwanie kaskadowe** (`DeleteBehavior.Cascade`). Skasowanie rekordu z `matches` usuwa więc automatycznie wszystko, co do niego należy. Z tego korzysta `DatabaseCleaner`.

### 4.2. Dane meczów

**`Match`** – jeden rozegrany mecz.

| Pole | Typ | Opis |
|---|---|---|
| `MatchId` (PK) | string | Identyfikator Riot, np. `EUN1_3456789012`. |
| `Patch` | string | Patch w formacie `major.minor`, np. `15.8` (z `gameVersion`). |
| `DurationSeconds` | int | Czas gry w sekundach. |
| `PlayedAt` | DateTime | Data rozpoczęcia gry (UTC). |
| `QueueId` | int | Kolejka (420 = Ranked Solo, 440 = Flex, 400 = Normal Draft, 450 = ARAM…). |
| `IsCrawled` | bool | `true`, jeśli mecz zebrał crawler. `false`, jeśli został pobrany na żądanie użytkownika. Do statystyk championów używane są **tylko** mecze z crawlera, żeby nie zaburzać próby meczami wybranych graczy. |
| `HasTimeline` | bool | Czy do meczu dołączono dane z timeline (klatki, zdarzenia). |

**`MatchParticipant`** – jeden gracz w meczu (10 wierszy na mecz).

| Grupa pól | Pola |
|---|---|
| Tożsamość | `Id` (Guid, PK), `MatchId` (FK), `Puuid` (indeks), `GameName`, `TagLine`, `ParticipantNumber` (1–10, numer w timeline) |
| Rola | `ChampionId`, `ChampionName`, `TeamPosition` (`TOP`/`JUNGLE`/`MIDDLE`/`BOTTOM`/`UTILITY`), `TeamId` (100 = niebiescy, 200 = czerwoni), `IsWin` |
| Wyniki | `Level`, `Kills`, `Deaths`, `Assists`, `Cs`, `LaneMinions`, `JungleMinions`, `GoldEarned`, `TotalDamageDealtToChampions` |
| Wizja | `VisionScore`, `WardsPlaced`, `WardsKilled`, `DetectorWardsPlaced`, `VisionWardsBoughtInGame` |
| Struktury | `TurretKills`, `InhibitorKills`, `TurretPlatesTaken` |
| Ekwipunek | `Spell1Id`, `Spell2Id`, `ItemIds` (lista do 7 itemów) |
| Runy | `PrimaryStyleId`, `SubStyleId`, `KeystoneId`, `OffensePerk`, `FlexPerk`, `DefensePerk` (odłamki) |
| Wskaźniki Riot | `LaneCsAt10`, `DamagePerMinute`, `GoldPerMinute`, `VisionPerMinute`, `EarlyRoamKills`, `EarlyGankKills` |
| Z timeline (nullable) | `CsAt10/15`, `GoldAt10/15`, `XpAt10/15`, `SkillOrder` (np. `QWEQQRQ…`) |
| Heurystyki (nullable) | `DeathsToGanks`, `GankKills`, `RoamCount`, `MinutesOnLane` (patrz 6.6) |

**`MatchTeam`** – podsumowanie drużyny (2 wiersze na mecz): `TeamId`, `IsWin`, `Kills`, `Dragons`, `Barons`, `Heralds`, `Grubs`, `Atakhans`, `Towers`, `Inhibitors`, `FirstBlood`, `FirstTower`, `FirstDragon`, `FirstBaron` oraz `TeamfightsWon` (liczone z timeline).

**`MatchBan`** – ban w meczu: `MatchId`, `TeamId`, `ChampionId`. Pomijane są bany o `ChampionId = -1` (brak bana).

**`ParticipantRunes`** – pojedyncza runa gracza: `Slot` (kolejność: najpierw drzewo główne, potem poboczne), `StyleId`, `PerkId`, `Var1..Var3` (wartości zmienne z meczu).

### 4.3. Dane z timeline

Tabele wypełniane z endpointu *match timeline* Riot API.

| Encja | Klucz | Opis |
|---|---|---|
| `ParticipantFrame` | (`MatchParticipantId`, `Minute`) | Stan gracza co minutę: `TotalGold`, `CurrentGold`, `Xp`, `Level`, `Cs`, pozycja `X`/`Y`. |
| `ParticipantItemPurchase` | (`MatchParticipantId`, `Order`) | Kolejne zakupy: `ItemId`, `TimestampMs`. Cofnięte zakupy (`ITEM_UNDO`) są usuwane. |
| `MatchObjectiveEvent` | `Id` | Obiektyw: `Type` (np. `DRAGON`, `BARON_NASHOR`, `TOWER_BUILDING`), `SubType`, `TeamId` (drużyna, która zdobyła obiektyw), `LaneType`, `TimestampMs`. |
| `MatchKillEvent` | `Id` | Zabójstwo: `KillerId`, `VictimId`, `AssistIds`, pozycja `X`/`Y`, `Bounty`, `ShutdownBounty`, `TimestampMs`. |

### 4.4. Statystyki championów (wyliczane)

**`ChampionStatsInfo`** to snapshot statystyk jednego championa na jednej pozycji w danym patchu.

| Pole | Opis |
|---|---|
| `Id`, `ChampionId`, `ChampionName`, `TeamPosition`, `Patch` | Identyfikacja |
| `Games` | Liczba gier |
| `WinRate`, `PickRate`, `BanRate` | **Ułamki 0–1** (np. `0.523`) |
| `CreatedAt` | Czas wygenerowania snapshotu |

Tabele podrzędne (każda z kluczem obcym `ChampionStatsInfoId`):

| Encja | Zawartość | Skala `WinRate`/`PickRate` |
|---|---|---|
| `ChampionStatsSpells` | para spelli (`Spell1Id` ≤ `Spell2Id`), `PickRate` | procenty 0–100 |
| `ChampionStatsItems` | `ItemId`, `Games`, `WinRate`, `PickRate` | procenty 0–100 |
| `ChampionStatsRunePage` | keystone + drzewo główne + poboczne (top 10) | procenty 0–100 |
| `ChampionStatsRune` | pojedyncza runa (`PerkId`) | procenty 0–100 |
| `ChampionStatsShard` | zestaw odłamków (top 5) | procenty 0–100 |
| `ChampionStatsSkillOrder` | kolejność pierwszych 11 skilli (top 3) | procenty 0–100 |
| `ChampionStatsBuildOrder` | pierwsze 3 ukończone itemy (top 5) | procenty 0–100 |

> **Uwaga:** wartości w głównym wierszu `ChampionStatsInfo` są ułamkami (0–1), a w tabelach podrzędnych procentami (0–100). Frontend uwzględnia tę różnicę.

Snapshoty **nie są kasowane z bazy**. Seria przeliczeń z bieżącego patcha oraz ostatni snapshot z każdego poprzedniego patcha zasilają wykres trendu winrate (patrz 6.3.1 i 8.4). Pozostałe, starsze snapshoty nie są używane.

### 4.5. Tabele pomocnicze

**`CrawlPlayer`** – pula graczy dla crawlera.

| Pole | Opis |
|---|---|
| `Puuid` (PK) | Identyfikator gracza |
| `Platform` | Platforma, np. `eun1` |
| `Tier` | Ranga, z której pochodzi gracz |
| `LastCrawledAt` | Kiedy ostatnio pobrano jego mecze (`null` = jeszcze nigdy) |
| `EmptyCrawls` | Ile razy z rzędu gracz nie miał nowych meczów. Po 3 takich próbach jest usuwany z puli. |

**`KnownPlayer`** – każdy gracz, którego widzieliśmy w jakimkolwiek meczu. Służy do **podpowiedzi przy wyszukiwaniu** oraz losowania gracza, bo Riot API nie ma wyszukiwania po fragmencie nicku.

Pola: `Puuid` (PK), `GameName`, `TagLine`, `NameLower`, `TagLower` (do wyszukiwania bez względu na wielkość liter), `ChampionId`/`ChampionName` (ostatnio grany), `Games`, `LastPlayedAt`. Na `NameLower` jest indeks `text_pattern_ops` (szybkie wyszukiwanie po prefiksie), a w bazie włączone jest rozszerzenie `pg_trgm`.

---

## 5. Modele DTO

W projekcie występują trzy rodzaje modeli, które łatwo pomylić:

| Rodzaj | Katalog | Cel |
|---|---|---|
| **Encje bazy** | `DbModels/` | Odwzorowanie tabel (rozdział 4). |
| **Modele Riot** | `Models/` (`MatchDto`, `TimelineDto`, `AccountDto`, `RankDto`…) | Deserializacja odpowiedzi Riot API. Zawierają tylko pola, których używamy. |
| **DTO odpowiedzi API** | `DTO/`, `Models/Champion`, `Models/Stats` | Kształt JSON-a zwracanego frontendowi. |

### 5.1. Koperta odpowiedzi `ResponseDto<T>`

Serwisy zwracają jednolity wrapper, który kontrolery tłumaczą na kody HTTP (`StatusCodeHelper.SafeResponse`):

```json
{
  "isSuccess": true,
  "statusCode": 200,
  "message": "success",
  "data": { }
}
```

`ResponseRiotDto<T>` to uproszczona wersja (`statusCode` + `data`) używana wewnętrznie przez `RiotClient`, żeby serwisy same decydowały, co zrobić z błędem Riota.

### 5.2. Najważniejsze DTO

| DTO | Użycie | Zawartość |
|---|---|---|
| `PlayerProfileDTO` | `GET /api/player/get/...` | `puuid`, `gameName`, `tagLine`, `profileIconId`, `summonerLevel`, `ranks[]` (`RankedInfoDTO` z wyliczanym `winRate`) |
| `PaginatedMatchHistoryDTO` | `GET /api/player/{puuid}/matches` | `page`, `pageSize`, `totalItems`, `matches[]` (`MatchSummaryDTO`) |
| `MatchSummaryDTO` | element historii | wynik, czas, kolejka, patch, champion gracza, KDA, CS i lista 10 uczestników (`MatchParticipantSummaryDTO`) |
| `PlayerSearchHitDTO` | `GET /api/player/search` | podpowiedź gracza: nick, tag, ostatni champion, liczba gier |
| `FullAccountInfoDto` | `GET /api/player/account-info/...` | konto, poziom, ostatnie ID meczów, rangi |
| `MatchDetailsDto` | `GET /api/match/{id}` | pełne dane meczu: uczestnicy (`MatchParticipantDetailDto`), zabójstwa, walki drużynowe |
| `MatchParticipantDetailDto` | element powyżej | statystyki, itemy, zakupy, klatki złota, wskaźniki @10/@15, heurystyki, rozbicie złota (`GoldBreakdownDto`) |
| `LaneComparisonDto` | `GET /api/match/{id}/lane/{puuid}` | `player` i `opponent` (`LanePlayerDto`) z wartościami na minutę |
| `TeamStatsDto` | `GET /api/match/{id}/teams` | sumy drużyny, obiektywy, „first” |
| `MatchTimelineDto` | `GET /api/match/{id}/timeline` | `goldDiff[]` (co minutę) i `objectives[]` |
| `StatsHelperDto` | `GET /api/stats/get` | `statsBans[]` (banrate championów) i `statsPositions[]` (championi per pozycja) |
| `ChampionDto` | `GET /api/champion/{name}/{position}` | statystyki championa, runy, odłamki, spelle, itemy, skille, buildy, trend (`ChampionTrendDto`) |
| `ChampionPositionDto`, `ChampionSearchDto` | pozycje championa, wyszukiwarka championów | pozycja i liczba gier / `championId`, nazwa, główna pozycja |
| `RandomPlayerDto` | `GET /api/known-player/random` | `gameName`, `tagLine` |

Dokładne definicje pól znajdują się w `api/DTO/PlayerDtos.cs`, `api/DTO/MatchDtos.cs` oraz `api/Models/`. Odpowiadające im typy po stronie frontendu są w `web/types/`.

---

## 6. Backend – jak to działa

### 6.1. Klient Riot API i rate limiter

`api/Client/RiotClient.cs`, `api/Client/RiotRateLimiter.cs`

Wszystkie zapytania do Riot API przechodzą przez `RiotClient`. Klucz jest dodawany jako nagłówek `X-Riot-Token`. Wszystkie metody korzystają ze wspólnej `GetAsync<T>`, która:

- przy błędzie **429** lub **5xx** ponawia zapytanie (maksymalnie 3 próby),
- czeka tyle, ile Riot poda w nagłówku `Retry-After` (domyślnie `2 s × numer próby`),
- zwraca `ResponseRiotDto` ze statusem i danymi.

Riot ma dwa poziomy routingu i klient obsługuje oba: **regionalny** (`europe` – konta i mecze) oraz **platformowy** (`eun1` – podsumowanie gracza, rangi, listy graczy z lig).

**Rate limiter** (`RiotRateLimiter`, singleton) pilnuje jednocześnie dwóch okien: sekundy i 2 minut, osobno dla każdego hosta/regionu. Klucz developerski ma limit **20 zapytań/s i 100 zapytań/2 min**. Limiter dzieli ten limit na dwie pule:

| Ruch | Limit na sekundę | Limit na 2 minuty | Zachowanie przy przekroczeniu |
|---|---|---|---|
| Użytkownik | 19 | 98 | Czeka maksymalnie 3 s. Jeśli nie zdąży, zwraca `429` zamiast zawieszać stronę. Przy `Retry-After` > 2 s nie ponawia. |
| Tło (crawler, `IsBcg = true`) | 14 (`20 × 0.7`) | 70 (`100 × 0.7`) | Czeka tak długo, jak trzeba. |

Obie pule liczą się do **jednej wspólnej historii zapytań** danego regionu. Zapytania użytkownika zużywają więc także budżet crawlera, a ten zawsze zostawia zapas (domyślnie 30%) na ruch użytkowników. Udział tła zmienia zmienna `CRAWLER_RATE_SHARE`.

Dodatkowo `RiotClient` pobiera z Data Dragon aktualną wersję gry (`GetCurrentVersionAsync`) oraz listę **ukończonych itemów** (`GetCompletedItemIdsAsync`, z cache w pamięci). Do ukończonych zaliczają się itemy zbudowane z komponentów, niebędące butami, consumable ani trinketami, kupowalne na Summoner's Rift, o koszcie co najmniej 1000 złota. Lista służy do wyliczania kolejności budowania.

### 6.2. Crawler

`api/Crawler/Crawler.cs`, `api/Services/CrawlerService.cs`, `api/Helpers/RandomRankGenerator.cs`, `api/Helpers/MatchMapper.cs`

`Crawler` to `BackgroundService` uruchamiany tylko przy `CRAWLER_ENABLED=true`. W pętli zbiera rankingowe mecze solo/duo (kolejka 420) z serwera EUNE. Jedna tura:

```mermaid
flowchart TD
    A[Start tury] --> B[Ustal aktualny patch: max z Data Dragon i najnowszego meczu w bazie]
    B --> C[Policz mecze z crawlera w tym patchu i dni od startu patcha]
    C --> D{target = min LIMIT, max krzywa, maxPerRun<br/>brakuje = target - zebrane}
    D -->|brakuje <= 0| Z[Przerwa CRAWL_TIME_MINUTES]
    D -->|brakuje > 0| E[quota = min brakuje, maxPerRun<br/>graczy do odpytania = quota/10, 3..30]
    E --> F{Malo graczy do odpytania?}
    F -->|tak| G[Losuj range, pobierz losowa strone ligi, dodaj nowych graczy]
    F -->|nie| H
    G --> H[Pobierz ID meczow graczy: kolejka 420, od startu patcha]
    H --> I[Zapisz wynik crawlu graczy, usun nieaktywnych]
    I --> J[Odfiltruj mecze juz w bazie, wymieszaj, wez quota]
    J --> K[Dla kazdego: pobierz mecz, pomin inny patch, co 3. dolacz timeline, zapisz]
    K --> Z
    Z --> A
```

**Krzywa zbierania.** Docelowa liczba meczów w patchu rośnie wykładniczo od jego początku:

```
target(dni) = MATCH_LIMIT × (1 − e^(−dni / CRAWL_CURVE_DAYS))
```

Dzięki temu zaraz po nowym patchu zbieramy mecze szybko, a potem tempo maleje, aż do limitu `MATCH_LIMIT` (szczegóły i przykładowe wartości w 6.2.1). Minimum na turę to `CRAWL_MAX_PER_RUN`, żeby przy świeżym patchu crawler od razu ruszył.

**Pula graczy.** Do puli (`CrawlPlayers`) dodawani są gracze z losowej rangi (Gold, Platinum, Emerald, Diamond) i losowej dywizji, z losowej strony (1–10) listy ligi. Losowanie ma uśrednić dane między rangami. Gracz jest „do odpytania”, jeśli nigdy nie był crawlowany albo ostatni crawl był ponad **6 godzin** temu. Po 3 próbach bez żadnego nowego meczu gracz jest usuwany z puli.

**Wykrywanie nowych graczy** (`DiscoverNewPlayersAsync`) działa tylko wtedy, gdy pula jest za mała (`poolLow`), i dotyczy najwyżej 3 meczów na turę. Dla każdego nowego gracza trzeba osobno pobrać rangę, więc ograniczenie chroni limit zapytań.

**Timeline** (dodatkowe zapytanie, bardzo duży JSON) jest pobierany tylko dla co trzeciego zapisanego meczu. Reszta meczów ma statystyki podstawowe, ale bez klatek i zdarzeń. Statystyki kolejności skilli i budowania liczone są wyłącznie z meczów z timeline.

**Odporność.** Wyjątek w turze jest logowany, crawler czeka 30 sekund i działa dalej. Zatrzymanie aplikacji (`CancellationToken`) kończy pętlę bez błędu. Mecze są deduplikowane na poziomie identyfikatorów, a przed zapisem sprawdzane jest, czy ich nie ma już w bazie.

**`MatchMapper`** zamienia ogromny JSON meczu na encje. Z ponad 100 pól na gracza zostaje ok. 40: champion, pozycja, wynik, KDA, CS, spelle, itemy, runy (drzewo główne i poboczne, keystone, wszystkie runy, odłamki), wizja, złoto i obrażenia. Z obiektu `challenges` brane są tylko wybrane wskaźniki.

#### 6.2.1. Parametry crawlera i limitera – szczegółowo

Zachowanie crawlera i limitera sterują zmienne środowiskowe. Używana konfiguracja produkcyjna:

```env
CRAWL_CURVE_DAYS=4
CRAWL_MAX_PER_RUN=300
MAX_CRAWL_PLAYERS=5000
RIOT_RATE_PER_SECOND=20
RIOT_RATE_PER_2MIN=100
CRAWLER_RATE_SHARE=0.7
```

**`CRAWL_CURVE_DAYS=4` – tempo zbierania meczów w patchu.**
Zmienna to stała czasowa τ (tau) krzywej, według której crawler wylicza, ile meczów powinien mieć w bazie `t` dni po starcie patcha:

```
cel(t) = MATCH_LIMIT × (1 − e^(−t / τ))      (zawsze co najmniej CRAWL_MAX_PER_RUN, nigdy więcej niż MATCH_LIMIT)
```

Czas `t` liczony jest od najstarszego meczu z crawlera w aktualnym patchu. Gdy w patchu nie ma jeszcze ani jednego meczu, `t = 0`, a cel wynosi `CRAWL_MAX_PER_RUN`. Dzięki temu crawler od razu rusza. Pierwsze zapytanie o ID meczów sięga 2 dni wstecz, bo nie ma jeszcze punktu odniesienia.

W każdej turze crawler porównuje cel z liczbą już zebranych meczów. Jeśli brakuje meczów, pobiera ich najwyżej `CRAWL_MAX_PER_RUN`. Jeśli cel jest osiągnięty, czeka do następnej tury. Krzywa jest więc „sufitem” tempa, a nie stałym harmonogramem.

Przykład dla `τ = 4` i `MATCH_LIMIT = 75000` (wartość domyślna):

| Dzień patcha | Cel (mecze w bazie) | Udział limitu |
|---|---|---|
| 0 | 300 (minimum na turę) | – |
| 1 | ≈ 16 600 | 22% |
| 2 | ≈ 29 500 | 39% |
| 3 | ≈ 39 600 | 53% |
| 4 | ≈ 47 400 | 63% |
| 7 | ≈ 62 000 | 83% |
| 10 | ≈ 68 800 | 92% |
| 14 | ≈ 72 700 | 97% |

Patche *League of Legends* wychodzą mniej więcej co 2 tygodnie, więc `τ = 4` oznacza, że pod koniec patcha baza zbliża się do limitu (97% po 14 dniach). Większe `τ` rozciąga zbieranie w czasie, mniejsze przyspiesza je na początku. Zmniejsza się wtedy nowe dane pod koniec patcha, a baza wcześniej osiąga limit rozmiaru.

**`CRAWL_MAX_PER_RUN=300` – maksymalna liczba meczów na turę.**
Wyznacza także liczbę graczy odpytywanych w turze: `graczy = clamp(quota / 10, 3, 30)`, gdzie `quota` to mniejsza z liczb: brakujące mecze i `CRAWL_MAX_PER_RUN`. Dla 300 meczów crawler odpytuje 30 graczy (każdy gracz to jedno zapytanie o listę ID, do 100 ID). Z puli nowych ID odrzucane są mecze już zapisane, reszta jest tasowana i obcinana do `quota`. Przy małych brakach (np. 50 meczów) tura jest odpowiednio mniejsza, ale odpytuje nie mniej niż 3 graczy.

**`MAX_CRAWL_PLAYERS=5000` – rozmiar puli graczy.**
Pula to tabela `CrawlPlayers`. Gracz jest „do odpytania”, gdy nigdy nie był crawlowany lub ostatni crawl był ponad 6 godzin temu. Pula jest uzupełniana tylko wtedy, gdy:

1. gracz do odpytania jest mniej niż dwukrotność liczby graczy na turę (`do odpytania < 2 × graczy_na_turę`) **i** w tabeli jest mniej niż `MAX_CRAWL_PLAYERS` graczy (to warunek „`poolLow`”),
2. a dodatkowo graczy do odpytania jest mniej niż graczy na turę. Wtedy crawler losuje rangę (Gold/Platinum/Emerald/Diamond), dywizję i stronę ligi (1–10) i dodaje nowych graczy z tej strony (ok. 200 na stronę).

Gdy pula osiągnie 5000, nowi gracze przestają być dodawani, a pula odświeża się tylko dzięki usuwaniu nieaktywnych graczy (3 próby bez nowego meczu). Limit chroni bazę przed nieograniczonym rozrostem tabeli i skraca czas przeglądania puli. W trybie `poolLow` crawler dodatkowo szuka nowych graczy w pobranych meczach (maks. 3 mecze na turę, bo każdy nowy gracz to osobne zapytanie o rangę).

**`RIOT_RATE_PER_SECOND=20`, `RIOT_RATE_PER_2MIN=100` – limity klucza Riot.**
To rzeczywiste limity klucza developerskiego. Zmienne istnieją po to, by po uzyskaniu klucza produkcyjnego (wyższe limity) nie zmieniać kodu. Limiter nigdy nie wykorzystuje ich w całości (patrz niżej).

**`CRAWLER_RATE_SHARE=0.7` – jaką część limitu może zużyć tło.**
Z tych trzech wartości limiter wylicza dwie pule (dla każdego regionu osobno):

| Pula | Na sekundę | Na 2 minuty | Wzór |
|---|---|---|---|
| Tło (crawler) | 14 | 70 | `limit × share` (zaokrąglone w dół, min. 1) |
| Użytkownik | 19 | 98 | `limit − 1` na sekundę, `limit − 2` na 2 minuty |

Obie pule liczą się do **jednej wspólnej historii zapytań** regionu. Zapytania użytkownika zużywają więc także budżet crawlera. Dopóki ruch użytkowników jest umiarkowany, crawler ma gwarantowane 70% limitu, a 30% (oraz margines 1–2 zapytań) zostaje na żądania z przeglądarki. Wartość jest obcinana do zakresu 0,1–1,0. Ustawienie `1.0` oznacza brak rezerwy, a więc ryzyko błędów 429 dla użytkowników.

**Szacunkowa przepustowość.** Tura po 300 meczów to ok. 430 zapytań: 300 meczów, ok. 100 timeline (co trzeci mecz), 30 list ID graczy i pojedyncze zapytania pomocnicze. Przy limicie tła 70 zapytań na 2 minuty (35/min) trwa to ok. 12 minut, do czego dochodzi przerwa `CRAWL_TIME_MINUTES` (domyślnie 10). Jedna pełna tura zajmuje więc ok. 22 minuty i daje maksymalnie **ok. 19–20 tys. meczów na dobę**. W praktyce to **limit Riot API, a nie konfiguracja, jest wąskim gardłem**. Krzywa z `τ = 4` w pierwszych dniach patcha (cel ≈ 16,6 tys. po 1. dniu) jest zbliżona do tej przepustowości. Liczby są szacunkowe i zależą m.in. od ruchu użytkowników oraz od tego, ile ID z list graczy jest już w bazie.

### 6.3. Statystyki championów

`api/Stats/StatsBcg.cs`, `api/Services/StatsService.cs`

`StatsBcg` co `STATS_TIME_MINUTES` wywołuje `GenerateStats`. Algorytm:

1. Ustal aktualny patch. Do obliczeń brane są tylko mecze z crawlera (`IsCrawled`) z tego patcha.
2. Pobierz uczestników z przypisaną pozycją oraz liczbę meczów z banem każdego championa.
3. Pogrupuj po (champion, pozycja). Dla każdej grupy policz:
   - **winrate** = wygrane / gry,
   - **pickrate** = gry / wszystkie mecze,
   - **banrate** = mecze z banem championa / wszystkie mecze,
   - **spelle**: pary bez znaczenia kolejności (Flash+Ignite = Ignite+Flash),
   - **itemy**: każdy item liczony raz na grę,
   - **runy**: strony run (top 10), pojedyncze runy, zestawy odłamków (top 5),
   - **kolejność skilli**: pierwsze 11 poziomów, top 3 (tylko mecze z timeline),
   - **kolejność budowania**: pierwsze 3 ukończone itemy, top 5 (tylko mecze z timeline).
4. Zapisz nowy snapshot w jednej transakcji. Stare snapshoty zostają w bazie (patrz 6.3.1).

Jeśli łączna liczba meczów w bazie osiągnęła `MATCH_LIMIT`, przeliczanie jest pomijane.

`GET /api/stats/get` zwraca najnowszy snapshot: banrate wszystkich championów i listy championów pogrupowane po pozycjach. Na liście są tylko championi z **co najmniej 50 grami** na danej pozycji.

#### 6.3.1. Cykl życia statystyk przy nowym patchu

Statystyki są zawsze liczone **wyłącznie dla aktualnego patcha**. Aktualny patch to wyższa z dwóch wersji: najnowszej wersji z Data Dragon i najnowszego patcha meczu z crawlera w bazie (format `major.minor`, np. `15.8`). Gdy wychodzi nowy patch, przebiega to tak:

1. **Wykrycie.** Crawler, `StatsBcg` i `DatabaseCleaner` przy najbliższym przebiegu widzą nowy numer patcha.
2. **Zbieranie od zera.** Liczba meczów crawlera w nowym patchu wynosi 0, więc krzywa startuje od początku (patrz 6.2.1). Mecze z innego patcha są odrzucane przy zapisie.
3. **Pierwszy snapshot.** Gdy w bazie pojawią się mecze nowego patcha, `StatsBcg` tworzy snapshot z jego statystykami. Do tego czasu strona pokazuje ostatni snapshot poprzedniego patcha. Statystyk nie przeliczamy, jeśli w nowym patchu nie ma jeszcze żadnego meczu.
4. **Kolejne snapshoty.** Co `STATS_TIME_MINUTES` powstaje nowy snapshot, więc w trakcie patcha statystyki się doprecyzowują. Strona zawsze pokazuje najnowszy snapshot, a ich seria tworzy wykres trendu w obrębie patcha.
5. **Czyszczenie meczów.** `DatabaseCleaner` usuwa mecze ze wszystkich starszych patchy (razem z uczestnikami, runami i timeline), co zwalnia miejsce w bazie.

**Statystyki z poprzednich patchów.** Dane surowe starych patchy znikają (krok 5), ale **z każdego poprzedniego patcha zachowuje się tylko jego najnowszy snapshot**, czyli końcowy wynik tego patcha. Wykres „Patche” na stronie championa (`trend.previousPatches`) zestawia aktualny patch z ostatnimi snapshotami poprzednich patchów (do 10 wstecz), po jednym punkcie na patch. Seria snapshotów z całego bieżącego patcha trafia do wykresu „Aktualny patch” (`trend.currentPatchHistory`).

> W kodzie wybierany jest wyłącznie ostatni snapshot z poprzednich patchów (`ChampionService`), ale pozostałe, starsze snapshoty nie są fizycznie kasowane z bazy. Zajmują miejsce, choć nie są nigdzie używane. Czyszczenie ich jest na liście usprawnień (rozdział 10).

### 6.4. Czyszczenie bazy

`api/DatabaseCleaner/DatabaseCleaner.cs`, `api/Services/DbCleanerService.cs`

Statystyki dotyczą aktualnego patcha, więc mecze ze starszych patchy są zbędne i zajmują miejsce. `DatabaseCleaner` co `CLEANER_TIME_MINUTES` ustala najnowszy patch i usuwa mecze o innym patchu **partiami po 500** (żeby nie przekroczyć limitów czasu zapytania). Dzięki kaskadom razem z meczem znikają jego uczestnicy, runy, timeline i zdarzenia. Snapshoty statystyk (`ChampionStatsInfo`) nie są usuwane, bo tworzą historię trendów.

### 6.5. Dane na żądanie: profil, historia i mecz

**Profil** (`PlayerService.GetProfileAsync`): trzy zapytania do Riot API: konto po Riot ID (`europe`), podsumowanie po `puuid` (`eun1`) i rangi (`eun1`).

**Historia meczów** (`GetMatchHistoryAsync`): pobiera ID ostatnich meczów gracza (maksymalnie 100, czyli limit Riot), wycina żądaną stronę, sprawdza, które mecze są już w bazie, a **brakujące pobiera równolegle z Riota i zapisuje**. Baza działa więc jako cache, a kolejne wejścia na profil są szybsze.

**Mecz** (`MatchService.LoadMatchAsync`): wszystkie endpointy `/api/match/*` korzystają z jednej metody:

1. Jeśli mecz jest w bazie **kompletny** (drużyny + timeline), zwraca go.
2. W przeciwnym razie zakłada blokadę per `matchId` (`SemaphoreSlim`), żeby kilka równoległych żądań nie pobierało i nie zapisywało tego samego meczu.
3. Gdy mecz jest w bazie, ale bez timeline (mecz z crawlera lub z historii), pobiera sam timeline i dokleja go (`AttachTimelineAsync`).
4. Gdy meczu nie ma, pobiera mecz i timeline z Riota, mapuje i zapisuje (`TrySaveMatchAsync`). Naruszenie unikalności klucza (równoległy zapis) jest obsługiwane i ignorowane.

### 6.6. Heurystyki z timeline

`api/Helpers/TimelineMapper.cs`, `MapZones.cs`, `Teamfights.cs`, `GoldBreakdown.cs`

Riot nie podaje wprost informacji typu „zginął przez ganka”, więc część wskaźników jest **wyliczana przybliżeniami** na podstawie pozycji i zdarzeń:

| Wskaźnik | Jak jest liczony |
|---|---|
| **Strefa mapy** (`MapZones`) | Współrzędne `(x, y)` mapują się na strefę: baza (rogi mapy), mid (`|x − y| < 1500`), top (`x < 2500` lub `y > 12500`), bot (`y < 2500` lub `x > 12500`), pozostałe to dżungla. |
| `MinutesOnLane` | Liczba klatek z minut 2–14, w których gracz był w strefie swojej linii. |
| `DeathsToGanks` / `GankKills` | Zabójstwo przed 14. minutą, w strefie linii ofiary, w którym zabójcą lub asystującym był jungler wrogiej drużyny. |
| `RoamCount` | Zabójstwa i asysty przed 14. minutą w strefie linii innej niż własna. |
| **Walki drużynowe** (`Teamfights`) | Zabójstwa oddzielone mniej niż 15 s tworzą grupę. Jest ona walką, jeśli uczestniczyło w niej co najmniej 3 graczy z każdej drużyny. Wygrywa drużyna z większą liczbą zabójstw. |
| **Rozbicie złota** (`GoldBreakdown`) | Zabójstwa: dokładne (bounty + shutdown). Struktury: wieża ≈ 275, płytka ≈ 125. Baron: 300 za barona drużyny. Farma: CS linii ≈ 21 i dżungli ≈ 30. Reszta to „pasywne i inne”. |
| **Kolejność skilli** | Zdarzenia `SKILL_LEVEL_UP` zapisane jako ciąg liter `Q/W/E/R`. |
| **Zakupy** | Zdarzenia `ITEM_PURCHASED`, z usunięciem cofniętych (`ITEM_UNDO`). |

Wskaźniki rozbicia złota i gankowania są **estymacjami**, co widać też w interfejsie (podpowiedzi „przybliżenie”).

### 6.7. Pozostałe elementy

- `Program.cs`: konfiguracja aplikacji (DotNetEnv, baza, DI, CORS z `FRONTEND_ORIGIN`, serwisy w tle).
- `KnownPlayerDbService`: losowanie gracza (`ORDER BY random()`).
- `MatchDbService.UpsertKnownPlayersAsync`: przy każdym zapisanym meczu aktualizuje `knownPlayers` jednym zapytaniem `INSERT … ON CONFLICT DO UPDATE`, zwiększając licznik gier i odświeżając nick, jeśli gracz zmienił nazwę.
- `StatusCodeHelper`: tłumaczy `ResponseDto` na kody HTTP (200, 401, 403, 404, 429, 500, 502, 503, 504; inne → 204).

---

## 7. Dokumentacja API

Adres bazowy lokalnie: `http://localhost:5074`. Wszystkie endpointy używają metody `GET` i zwracają JSON.

Jeśli nie zaznaczono inaczej, odpowiedź ma kopertę `ResponseDto` (patrz 5.1), a właściwe dane są w polu `data`.

| Endpoint | Opis |
|---|---|
| `GET /api/player/get/{gameName}/{tagLine}` | Profil gracza i rangi |
| `GET /api/player/{puuid}/matches?page=1&pageSize=5` | Historia meczów (bez koperty) |
| `GET /api/player/search?q=` | Podpowiedzi graczy z bazy |
| `GET /api/player/account-info/{nick}/{tag}` | Konto i ostatnie ID meczów |
| `GET /api/match/{matchId}` | Szczegóły meczu |
| `GET /api/match/{matchId}/lane/{puuid}` | Porównanie z przeciwnikiem z linii |
| `GET /api/match/{matchId}/teams` | Statystyki drużyn |
| `GET /api/match/{matchId}/timeline` | Różnica złota i obiektywy |
| `GET /api/stats/get` | Statystyki na stronę główną i tier listę |
| `GET /api/champion/{name}/{position}` | Pełne statystyki championa na pozycji |
| `GET /api/champion/{name}` | Pozycje, na których champion jest grany |
| `GET /api/champion/search/{query}` | Wyszukiwarka championów |
| `GET /api/known-player/random` | Losowy gracz (bez koperty) |
| `GET /api/crawler/players` | Pula graczy crawlera (bez koperty) |

Wartości `position`: `TOP`, `JUNGLE`, `MIDDLE`, `BOTTOM`, `UTILITY`.

### 7.1. `GET /api/player/get/{gameName}/{tagLine}`

Tag podajemy bez znaku `#`. Zwraca profil z rangami.

```json
{
  "isSuccess": true,
  "statusCode": 200,
  "message": "success",
  "data": {
    "puuid": "Zi5oG3qHeVw5...",
    "gameName": "Faker",
    "tagLine": "KR1",
    "profileIconId": 548,
    "summonerLevel": 154,
    "ranks": [
      {
        "queueType": "RANKED_SOLO_5x5",
        "tier": "GOLD",
        "rank": "I",
        "leaguePoints": 75,
        "wins": 45,
        "losses": 35,
        "winRate": 56.25,
        "hotStreak": true
      }
    ]
  }
}
```

Błędy: `404` (nie znaleziono konta), `429` (limit zapytań), `5xx` (błąd Riot API).

### 7.2. `GET /api/player/{puuid}/matches`

Parametry zapytania: `page` (domyślnie 1) i `pageSize` (domyślnie 5). Dostępne są maksymalnie 100 ostatnich meczów (limit Riot API). Dla `(page − 1) × pageSize ≥ 100` zwracana jest pusta lista. **Odpowiedź nie ma koperty.**

```json
{
  "page": 1,
  "pageSize": 5,
  "totalItems": 100,
  "matches": [
    {
      "matchId": "EUN1_3456789012",
      "isWin": true,
      "gameDurationInSeconds": 1845,
      "queueType": "Ranked Solo",
      "patch": "15.8",
      "lpChange": 0,
      "gameCreationTimestamp": "2026-03-30T14:30:00+00:00",
      "championName": "Ahri",
      "championId": 103,
      "stats": { "kills": 8, "deaths": 2, "assists": 11, "kda": 9.5, "totalMinionsKilled": 187 },
      "participants": [
        {
          "isCurrentPlayer": true,
          "gameName": "Faker", "tagLine": "KR1",
          "championId": 103, "championName": "Ahri",
          "teamPosition": "MIDDLE", "teamId": 100, "isWin": true,
          "kills": 8, "deaths": 2, "assists": 11,
          "summoner1Id": 4, "summoner2Id": 14,
          "items": [{ "itemId": 6655 }, { "itemId": 3020 }]
        }
      ]
    }
  ]
}
```

`lpChange` jest zawsze `0` (Riot API nie udostępnia zmiany LP).

### 7.3. `GET /api/player/search?q={tekst}`

`q` to fragment nicku lub `nick#tag`. Wymagane są co najmniej 2 znaki. Wyszukiwanie po prefiksie w tabeli `knownPlayers`, maksymalnie 8 wyników, posortowane po liczbie gier.

```json
{ "isSuccess": true, "statusCode": 200, "message": "success",
  "data": [ { "puuid": "...", "gameName": "Faker", "tagLine": "KR1",
              "championId": 103, "championName": "Ahri", "games": 12 } ] }
```

### 7.4. `GET /api/player/account-info/{nick}/{tag}`

Zwraca `puuid`, nick, tag, poziom, `recentMatchIds` (10 ostatnich) i `ranks`. Region gracza ustalany jest przez endpoint *region by-game*, z domyślną platformą `eun1`.

### 7.5. `GET /api/match/{matchId}`

Pełne szczegóły meczu. Przy pierwszym wywołaniu mecz (i timeline) jest pobierany z Riot API i zapisywany w bazie, co może potrwać dłużej niż kolejne wywołania.

```json
{
  "data": {
    "matchId": "EUN1_3456789012", "queueId": 420, "patch": "15.8",
    "durationSeconds": 1845, "playedAt": "2026-03-30T14:30:00", "hasTimeline": true,
    "participants": [ {
      "participantNumber": 1, "puuid": "...", "gameName": "Faker", "tagLine": "KR1",
      "championId": 103, "championName": "Ahri", "teamPosition": "MIDDLE", "teamId": 100,
      "isWin": true, "level": 17, "kills": 8, "deaths": 2, "assists": 11, "cs": 187,
      "gold": 14320, "damage": 28450, "visionScore": 22, "killParticipation": 67.9,
      "spell1Id": 4, "spell2Id": 14, "keystoneId": 8112, "subStyleId": 8300,
      "itemIds": [6655, 3020], "skillOrder": "QWEQQRQWQWRWWEEREE",
      "itemPurchases": [ { "itemId": 1056, "timestampMs": 1200 } ],
      "csAt10": 78, "goldAt10": 3900, "xpAt10": 4800, "csAt15": 121, "goldAt15": 6300, "xpAt15": 7900,
      "deathsToGanks": 0, "gankKills": null, "roamCount": 1, "minutesOnLane": 11,
      "goldFrames": [ { "minute": 1, "totalGold": 600, "currentGold": 100 } ],
      "goldBreakdown": { "kills": 2400, "structures": 550, "baron": 300, "farm": 5600, "passive": 5470, "total": 14320 }
    } ],
    "kills": [ { "timestampMs": 215000, "killerId": 1, "victimId": 6, "assistIds": [2],
                 "x": 4500, "y": 4800, "bounty": 300, "shutdownBounty": 0 } ],
    "teamfights": [ { "startMs": 612000, "endMs": 630000, "blueKills": 3, "redKills": 1,
                      "winnerTeamId": 100, "x": 7400, "y": 7200 } ]
  }
}
```

Pola oznaczone jako `null` oznaczają brak danych (np. brak timeline lub niedotyczące danej roli). `goldBreakdown` jest `null`, jeśli mecz nie ma timeline.

### 7.6. `GET /api/match/{matchId}/lane/{puuid}`

Porównanie gracza z przeciwnikiem z tej samej pozycji (`opponent` może być `null`). Wartości na minutę są liczone względem czasu gry.

```json
{ "data": {
    "player":   { "gameName": "Faker", "championName": "Ahri", "kda": 9.5,
                  "damagePerMinute": 925.2, "goldPerMinute": 465.7, "csPerMinute": 6.1,
                  "visionScore": 22, "visionPerMinute": 0.72, "laneCsAt10": 66,
                  "csAt10": 78, "goldAt10": 3900, "xpAt10": 4800,
                  "deathsToGanks": 0, "gankKills": null, "roamCount": 1, "minutesOnLane": 11 },
    "opponent": { "...": "te same pola" } } }
```

### 7.7. `GET /api/match/{matchId}/teams`

Tablica dwóch obiektów (po jednym na drużynę, `teamId` 100 i 200): `gold`, `damage`, `kills`, `deaths`, `assists`, `kda`, `visionScore`, `dragons`, `barons`, `heralds`, `grubs`, `atakhans`, `towers`, `inhibitors`, `firstBlood`, `firstTower`, `firstDragon`, `firstBaron`, `teamfightsWon`.

### 7.8. `GET /api/match/{matchId}/timeline`

```json
{ "data": {
    "hasTimeline": true, "durationSeconds": 1845,
    "goldDiff": [ { "minute": 5, "blueGold": 12450, "redGold": 11800, "diff": 650 } ],
    "objectives": [ { "type": "DRAGON", "subType": "FIRE_DRAGON", "teamId": 100,
                      "laneType": null, "timestampMs": 345000 } ] } }
```

`diff` > 0 oznacza przewagę niebieskiej drużyny. Dla meczu bez timeline `goldDiff` i `objectives` są puste.

### 7.9. `GET /api/stats/get`

Najnowszy snapshot statystyk. `banRate` i `pickRate`/`winRate` są **ułamkami 0–1**. W `statsPositions` są tylko championi z co najmniej 50 grami, posortowani po winrate malejąco.

```json
{ "data": {
    "statsBans": [ { "championId": 157, "championName": "Yasuo", "banRate": 0.213 } ],
    "statsPositions": [ { "teamPosition": "TOP", "stats": [
        { "championId": 122, "championName": "Darius", "games": 410, "winRate": 0.531, "pickRate": 0.062 } ] } ] } }
```

### 7.10. `GET /api/champion/{name}/{position}`

Pełne statystyki championa (nazwa niewrażliwa na wielkość liter). Zawiera listy posortowane malejąco: `spells`, `items`, `runePages`, `runes`, `shards`, `skillOrders`, `builds` (`buildOrders`) oraz `trend`.

```json
{ "data": {
    "championId": 103, "championName": "Ahri", "teamPosition": "MIDDLE", "patch": "15.8",
    "games": 540, "winRate": 0.521, "pickRate": 0.087, "banRate": 0.034,
    "spells": [ { "spell1Id": 4, "spell2Id": 14, "pickRate": 91.2 } ],
    "items":  [ { "itemId": 3020, "games": 480, "winRate": 53.1, "pickRate": 88.9 } ],
    "runePages": [ { "keystoneId": 8112, "primaryStyleId": 8100, "subStyleId": 8300,
                     "games": 300, "winRate": 54.0, "pickRate": 55.6 } ],
    "runes":  [ { "perkId": 8112, "games": 300, "winRate": 54.0, "pickRate": 55.6 } ],
    "shards": [ { "offensePerk": 5008, "flexPerk": 5008, "defensePerk": 5011,
                  "games": 200, "winRate": 52.0, "pickRate": 37.0 } ],
    "skillOrders": [ { "skillOrder": "QWEQQRQWQWR", "games": 150, "winRate": 55.0, "pickRate": 60.0 } ],
    "buildOrders": [ { "item1": 6655, "item2": 3020, "item3": 3157,
                       "games": 90, "winRate": 56.0, "pickRate": 40.0 } ],
    "trend": { "currentPatch": "15.8",
               "currentPatchHistory": [ { "patch": "15.8", "createdAt": "2026-03-30T12:00:00Z",
                                          "games": 540, "winRate": 0.521, "pickRate": 0.087, "banRate": 0.034 } ],
               "previousPatches": [ ] } } }
```

> Brak statystyk dla championa na danej pozycji daje w polu `statusCode` wartość `404`. Endpoint zwraca jednak HTTP `200` z kopertą `isSuccess: false`, więc frontend rozpoznaje ten przypadek po treści koperty.

### 7.11. Pozostałe endpointy

- `GET /api/champion/{name}` – lista `{ teamPosition, games }` posortowana po liczbie gier, albo `404`. Pierwsza pozycja to główna pozycja championa.
- `GET /api/champion/search/{query}` – do 8 championów `{ championId, championName, mainPosition }`. Najpierw dokładne dopasowanie, potem prefiks. Pusty `query` to `400`.
- `GET /api/known-player/random` – `{ "gameName": "...", "tagLine": "..." }` (bez koperty) albo `404` z komunikatem, gdy brak graczy.
- `GET /api/crawler/players` – tablica `CrawlPlayer` (bez koperty). Endpoint diagnostyczny.

### 7.12. Kody błędów

| Kod | Znaczenie |
|---|---|
| 200 | Sukces |
| 404 | Nie znaleziono gracza, meczu lub statystyk |
| 429 | Przekroczony limit zapytań do Riot API (lub oczekiwanie na slot trwało za długo) |
| 500 / 502 / 503 / 504 | Błąd serwera lub Riot API |

---

## 8. Frontend

Aplikacja w **Next.js 16** (App Router, React 19, Tailwind CSS 4) z ciemnym motywem. Strony renderowane są głównie jako komponenty serwerowe, które pobierają dane (`cache: "no-store"`), a interaktywne elementy (wyszukiwarka, filtry, wykresy) są komponentami klienckimi.

### 8.1. Strony

| Ścieżka | Plik | Opis |
|---|---|---|
| `/` | `app/page.tsx` | Strona główna: wyszukiwarka gracza z podpowiedziami (opóźnienie 200 ms, nawigacja strzałkami), przycisk „Losuj” i tablica Top 5 championów. |
| `/summoner/[nickname]/[tagline]` | `app/summoner/.../page.tsx` | Profil gracza: ikona, poziom, rangi, historia meczów z doczytywaniem kolejnych stron. |
| `/match/[matchId]/[puuid]` | `app/match/.../page.tsx` | Szczegóły meczu z perspektywy wybranego gracza. |
| `/champion` | `app/champion/page.tsx` | Tier lista championów. |
| `/champion/[name]` | `app/champion/[name]/page.tsx` | Przekierowanie na główną pozycję championa. |
| `/champion/[name]/[position]` | `app/champion/[name]/[position]/page.tsx` | Statystyki championa na pozycji. |

Przy ładowaniu stron wyświetlane są szkielety (`loading.tsx`, `components/ui/PageSkeletons.tsx`).

### 8.2. Komunikacja z backendem i Data Dragon

- `lib/api.ts` – funkcje `getStats`, `getPlayer`, `getMatches`, `getChampion`, `getChampionPositions`, `searchChampions`, `searchPlayers`, `getRandomPlayer` oraz zapytania o mecz (`getMatchDetails`, `getLaneComparison`, `getTeamStats`, `getMatchTimeline`). Funkcje meczowe używają `safeGet`, który zwraca `null` zamiast rzucać wyjątek, więc strona pokazuje komunikat zamiast się wywalać.
- `lib/ddragon.ts` – pobiera z **Data Dragon** wersję gry, nazwy i ikony itemów, run oraz spelli (po polsku, `pl_PL`) z cache na 24 godziny. Dla strony meczu wybierana jest wersja Data Dragon odpowiadająca patchowi meczu.
- `lib/objectives.ts` – ikony i polskie nazwy obiektywów (Community Dragon), formatowanie czasu.
- `lib/recentProfiles.ts` – ostatnio oglądane profile w `localStorage`.
- `lib/ui.ts` – wspólne style (zakładki, kolory winrate i tierów).

### 8.3. Strona główna i wyszukiwanie

`StatsBoard` pokazuje zakładki pozycji i trzy rankingi Top 5 (winrate, pickrate, banrate) z linkami do stron championów. Do rankingu winrate łapią się tylko championi grani na tyle często, by wynik był wiarygodny: co najmniej 100 gier i co najmniej 1,5% udziału w meczach (próg skaluje się razem z ilością danych w bazie). Dzięki temu wysoki winrate z kilkudziesięciu gier nie wchodzi na szczyt. Gdyby po filtrze zostało mniej niż 5 championów (np. na początku patcha), ranking bierze 5 najczęściej granych. `Navbar` zawiera wyszukiwarkę łączącą championów, graczy i ostatnio oglądane profile. Wyszukiwanie graczy działa na `knownPlayers`. Jeśli gracza tam nie ma, trzeba wpisać pełny nick i tag, a profil zostanie pobrany z Riot API.

### 8.4. Statystyki championa

Strona `/champion/{name}/{position}` pokazuje:

- winrate, pickrate, banrate i liczbę gier,
- przełącznik pozycji z aliasami (`adc`/`bot`, `jg`, `supp` itd.),
- **runy** (najczęstsza strona, z zaznaczoną najczęstszą runą w każdym rzędzie i WR/PR po najechaniu), **odłamki** i **spelle** (top 2 zestawy),
- **kolejność skilli** (siatka poziomów 1–18) i **kolejność budowania** (pierwsze 3 ukończone itemy),
- **itemy**: tylko kompletne (min. 2000 złota), buty osobno, bez trinketów i consumable, bez itemów w mniej niż 1% gier,
- **trend winrate** (`WinRateTrends`): zmiana w aktualnym patchu oraz porównanie z poprzednimi patchami.

### 8.5. Tier lista

`/champion` (`TierListClient`) wylicza tiery po stronie klienta w `components/TierCalculator.tsx`. Dla każdej roli osobno:

1. Winrate jest **korygowany do średniej roli** (shrinkage): `(wygrane + 2000 × średni_WR_roli) / (gry + 2000)`. Dzięki temu championi z małą próbą nie trafiają na szczyt przez kilka szczęśliwych gier.
2. Pickrate i banrate są pierwiastkowane (spłaszczenie wartości skrajnych).
3. Każdy składnik jest standaryzowany (z-score), a wynik łączny to: **0.6 × WR + 0.2 × PR + 0.2 × BR**, ponownie standaryzowany.
4. Próg tierów (wynik): **S+ ≥ 1.6**, **S ≥ 0.9**, **A ≥ 0.3**, **B ≥ −0.3**, **C ≥ −0.9**, reszta **D**.
5. Champion z mniej niż 50 grami lub pickrate poniżej 0,5% nie dostaje tieru (próbka za mała).

Użytkownik może filtrować rolę (All, Top, Jungle, Mid, ADC, Support) i sortować tabelę.

### 8.6. Szczegóły meczu

Strona meczu łączy dane z kilku endpointów (`Promise.all`) i składa je z komponentów:

| Komponent | Co pokazuje |
|---|---|
| `Scoreboard` | Tabela obu drużyn: KDA, CS, obrażenia, złoto, itemy, spelle, runy |
| `LaneComparison` | Porównanie gracza z przeciwnikiem z linii (statystyki na minutę, @10, heurystyki) |
| `GoldDiffChart` | Różnica złota drużyn w czasie |
| `PocketGoldChart` | Złoto gracza i przeciwnika w czasie |
| `GoldSources` | Źródła złota (farma, zabójstwa, struktury, baron, pasywne) |
| `ObjectiveTimeline` | Oś czasu obiektywów obu drużyn |
| `TeamStats` | Obiektywy i sumy statystyk drużyn |
| `KillMap` | Zabójstwa i walki drużynowe na minimapie (filtry: wszystkie / moje / walki) |
| `SkillGrid` | Kolejność rozwijania umiejętności |
| `BuildTimeline` | Zakupy pogrupowane w „powroty do bazy” (zakupy w odstępie < 45 s) |

`KillMap` przelicza współrzędne gry na pozycję na obrazku minimapy. Granice mapy w grze to ok. `x ∈ [−120, 14870]`, `y ∈ [−120, 14980]`, a oś Y jest odwracana (w grze zero jest na dole, w obrazku na górze).

---

## 9. Napotkane problemy i rozwiązania

### 9.1. Różne klucze Riot API = różne `puuid`

**Problem.** Na początku każdy z nas używał własnego klucza Riot API. Okazało się, że **Riot szyfruje `puuid` osobno dla każdego klucza**, więc ten sam gracz ma różny `puuid` w zależności od klucza. Gdy ktoś uruchamiał kod lokalnie, crawler zapisywał graczy i mecze z jednym `puuid`, a po przełączeniu się na inny klucz identyfikatory przestawały pasować. W bazie pojawiały się błędy i niespójności.

**Rozwiązanie.** Wszystkie zapytania o gracza wykonujemy po `puuid` uzyskanym z endpointu `by-riot-id`, a dane we wspólnej bazie muszą powstawać z **jednego klucza**. Crawler włączany jest wyłącznie flagą `CRAWLER_ENABLED`, więc lokalne uruchomienie samego API (bez crawlera) nie zapisuje do bazy graczy z innego klucza.

### 9.2. Rozmiar i złożoność odpowiedzi Riot API

**Problem.** JSON meczu ma ponad 100 pól na gracza plus obiekt `challenges`, a **timeline jest jeszcze większy**: setki zdarzeń i klatek z zagnieżdżonymi strukturami. Trudno było ustalić, które pola są potrzebne i jak się do nich dostać.

**Rozwiązanie.** Zbudowaliśmy własne, okrojone modele (`MatchDto`, `TimelineDto`) zawierające tylko wykorzystywane pola oraz mappery (`MatchMapper`, `TimelineMapper`), które zamieniają surowy JSON na encje. Przy analizie struktur korzystaliśmy z pomocy AI. W bazie zostaje tylko to, co jest potrzebne do statystyk i widoków.

### 9.3. Limity Riot API

**Problem.** Klucz developerski ma limit **20 zapytań/s i 100 zapytań/2 min**. Na początku często pojawiały się błędy `429`, a crawler zabierał limit użytkownikom.

**Rozwiązanie.** Na podstawie limitów policzyliśmy budżet zapytań (patrz 6.1): własny rate limiter z dwoma oknami czasowymi, dzielący limit na pulę użytkownika (95–98%) i pulę tła (70%), z ponawianiem po `Retry-After`. Crawler dobiera wielkość tury do budżetu (`quota`, liczba odpytywanych graczy), a timeline pobiera tylko dla co trzeciego meczu, bo to najdroższe zapytanie.

### 9.4. Pobieranie danych bez blokowania aplikacji

**Problem.** Dane trzeba pobierać z Riota tak, żeby w tle mogła pracować cała machina zbierania meczów, a użytkownik wciąż mógł wygodnie korzystać z aplikacji i nie wyczerpywał limitów.

**Rozwiązanie.**
- **Priorytet użytkownika:** zapytania użytkownika nie czekają w kolejce za crawlerem. Czekają najwyżej 3 sekundy, po czym dostają czytelny błąd zamiast zawieszonej strony.
- **Baza jako cache:** każdy mecz pobrany dla użytkownika jest zapisywany, więc kolejne wejście nie zużywa limitu.
- **Pobieranie równoległe** brakujących meczów historii i blokada per mecz (`SemaphoreSlim`), by uniknąć podwójnego pobierania.
- **Lazy-load timeline:** timeline dokładany jest dopiero wtedy, gdy ktoś otworzy szczegóły meczu.

### 9.5. Stabilny i rozsądny crawler

**Problem.** Crawler miał działać godzinami bez wywalania się, nie dublować meczów i graczy, nie przepalać limitów i nie zapełnić bazy. Trudne decyzje to m.in.: skąd brać graczy, ile meczów zbierać i jak często, jak nie zbierać w kółko meczów tych samych graczy.

**Rozwiązanie.** Crawler przeszedł kilka iteracji:
- Pierwsza wersja zbierała stałą liczbę graczy i meczów co ustalony czas. Tworzyła zbyt wiele danych i zapełniała bazę.
- Obecna wersja jest **patchocentryczna**: zbiera tylko mecze aktualnego patcha, według krzywej `MATCH_LIMIT × (1 − e^(−t/τ))`, z górnym limitem na turę.
- **Losowa ranga i strona ligi** zapewniają zróżnicowanie próby, a **tasowanie** meczów przed zapisem nie faworyzuje jednego gracza.
- Gracze bez nowych meczów trzy razy z rzędu są usuwani z puli. Ponowne odpytanie gracza następuje najwcześniej po 6 godzinach.
- Wykrywanie nowych graczy z pobranych meczów jest ograniczone (max 3 mecze na turę), bo wymaga dodatkowych zapytań o rangę.
- Błędy pojedynczego meczu nie przerywają tury. Błąd całej tury daje 30 s przerwy.
- Do statystyk używane są tylko mecze z crawlera (`IsCrawled`), żeby mecze oglądane przez użytkowników nie zniekształcały próby.

### 9.6. Przeniesienie współrzędnych zabójstw na minimapę

**Problem.** Szczegóły meczu zawierają współrzędne `x, y` zabójstw (w jednostkach gry), które trzeba było poprawnie nanieść na obraz minimapy: znaleźć rzeczywiste granice mapy, odwrócić oś Y i zachować proporcje. To samo dotyczy wykrywania stref (top/mid/bot/dżungla/baza) dla heurystyk ganków i roamów.

**Rozwiązanie.** Wyznaczyliśmy zakres współrzędnych mapy i przeliczamy je na procenty (`KillMap`), a strefy zdefiniowano geometrycznie w `MapZones` (przekątna dla mid, krawędzie dla top i bot, rogi dla baz). Wartości progowe dobieraliśmy doświadczalnie na prawdziwych meczach.

### 9.7. Brak wyszukiwania graczy w Riot API

**Problem.** Riot API pozwala znaleźć gracza tylko po pełnym `Nick#TAG`. Nie ma wyszukiwania po fragmencie, więc nie dało się zrobić podpowiedzi jak w op.gg.

**Rozwiązanie.** Każdy gracz zobaczony w jakimkolwiek meczu trafia do tabeli `knownPlayers` z indeksem na małych literach. Daje to podpowiedzi po prefiksie i funkcję losowania gracza. Tabela aktualizuje się przy każdym zapisie meczu, a przy pierwszym starcie jest uzupełniana z istniejących danych.

### 9.8. Mała próbka i rzetelność statystyk

**Problem.** Przy ograniczonej liczbie meczów kilku „mainów” danego championa może zawyżać winrate i psuć ranking.

**Rozwiązanie.** Próg minimalnej liczby gier (50) w statystykach, progi wiarygodności w rankingach Top 5 (min. 100 gier i 1,5% udziału w meczach) i, przede wszystkim, **korekta winrate do średniej roli** (priorytet bayesowski 2000 gier) w kalkulatorze tierów. Pomaga też losowanie rang crawlera.

### 9.9. Limity i niedostępność bazy – migracja z Supabase na Aiven

**Problem.** Aplikacja pracowała kilkanaście godzin, po czym nagle przestawała działać. Przyczyną były **limity darmowego planu Supabase**, które po pewnym czasie pracy (czas pracy i zasoby) były wyczerpywane. Dodatkowo 15 tys. meczów zajmowało ok. 150 MB.

**Rozwiązanie.**
- Przeniesienie bazy na **Aiven**, którego limity lepiej pasowały do naszego obciążenia.
- Ograniczenie rozmiaru danych: limit `MATCH_LIMIT`, czyszczenie starych patchy (`DatabaseCleaner`, partiami po 500), timeline tylko dla części meczów i zapisywanie wyłącznie potrzebnych pól.

### 9.10. Aktualizacja .NET i PostgreSQL

**Problem.** W trakcie pracy pojawiły się krytyczne luki bezpieczeństwa w używanych platformach, które wymusiły aktualizacje. Microsoft wydał m.in. awaryjną (*out-of-band*) aktualizację .NET 10.0.7 usuwającą podatność w ASP.NET Core Data Protection (CVE-2026-40372, podniesienie uprawnień, dotyczyła wersji 10.0.0–10.0.6) oraz kolejne poprawki bezpieczeństwa w późniejszych wydaniach. Również PostgreSQL wydawał kolejne wersje minor z poprawkami bezpieczeństwa o wysokim stopniu krytyczności, a starsze gałęzie kończyły okres wsparcia.

**Rozwiązanie.** Projekt działa na aktualnym .NET 10 (`net10.0`) z EF Core 10 i Npgsql 10, a baza (Aiven) jest utrzymywana w najnowszej wersji PostgreSQL. Aktualizacja wymagała dostosowania pakietów NuGet (`Microsoft.EntityFrameworkCore`, `Npgsql`, `Npgsql.EntityFrameworkCore.PostgreSQL`) do jednej wersji głównej oraz sprawdzenia migracji.

### 9.11. Niespójne dane z Riot (puste i brakujące pola)

**Problem.** Część pól w odpowiedziach bywa pusta: brak pozycji gracza w niektórych trybach, `championId = -1` w banach, obiekt `challenges` bywa pusty, a timeline nie zawsze da się pobrać.

**Rozwiązanie.** Modele i encje mają pola `nullable`, a interfejs odróżnia „0” od „brak danych” (wskaźniki z timeline i heurystyki są `null` bez timeline). Mapper pomija nieprawidłowe bany, a statystyki ignorują uczestników bez pozycji.

---

## 10. Ograniczenia 

**Ograniczenia obecnej wersji**

- Obsługiwany jest wyłącznie serwer **EUNE** (`eun1`). Platforma jest wpisana na stałe w kodzie.
- Klucz developerski Riot ma niskie limity. Tempo zbierania meczów jest ograniczone, a statystyki oparte o ok. kilkadziesiąt tysięcy meczów są mniej wiarygodne niż w dużych serwisach.



---

## 11. Narzędzia i technologie

Poza stackiem z rozdziału 1 podczas pracy korzystaliśmy z następujących narzędzi.

| Obszar | Narzędzie | Do czego służyło |
|---|---|---|
| Kod i współpraca | Git, GitHub | Wersjonowanie kodu, wspólna praca na gałęzi `main`. |
| Wdrożenie | Railway | Hosting backendu i frontendu, automatyczne wdrożenie po `git push`. |
| Baza danych | PostgreSQL na Aiven (wcześniej Supabase) | Przechowywanie meczów, graczy i statystyk (patrz 9.9). |
| ORM i migracje | Entity Framework Core 10, `dotnet ef` | Model bazy w kodzie i wersjonowanie schematu (katalog `api/Migrations`). |
| Konfiguracja | DotNetEnv (plik `.env`) | Klucze i parametry poza kodem (patrz 3). |
| Testowanie API | Postman (workspace w `postman/`), przeglądarka | Ręczne wywoływanie endpointów, sprawdzanie odpowiedzi. Przykładowe adresy są w `api/komendydotestowania`. |
| Dokumentacja | Markdown, Mermaid | `docs.md` i diagramy architektury oraz bazy. |
| Frontend | ESLint, Tailwind CSS, `react-icons` | Jakość kodu i interfejs. |
| Dane zewnętrzne | Riot Games API, Data Dragon, Community Dragon | Źródła danych (patrz 1). |
| Pomoc przy kodzie | Asystent AI | Analiza struktur JSON z Riot API, pomoc przy kodzie i dokumentacji (patrz 9.2). |

---

## 12. Nasze „przygody”, czyli jak to naprawdę szło

Rozdział 9 opisuje problemy technicznie. Tutaj to, co zapamiętaliśmy najbardziej.

- **Ten sam gracz, inne ID.** Największe zaskoczenie. Każdy miał własny klucz Riot API i okazało się, że `puuid` jest szyfrowany osobno dla każdego klucza. Przez dłuższy czas szukaliśmy „błędu w kodzie”, a winne były klucze.
- **Aplikacja, która umierała po nocy.** Działała kilkanaście godzin, po czym przestawała. Dopiero po czasie okazało się, że to limity darmowego planu bazy. Skończyło się przeprowadzką na Aiven.
- **Baza rosła szybciej, niż się spodziewaliśmy.** 15 tys. meczów to ok. 150 MB, więc musieliśmy pomyśleć o czyszczeniu starych patchy i o tym, które dane naprawdę zapisujemy.
- **Crawler w kilku wersjach.** Pierwsza wersja zbierała za dużo i zapychała bazę. Dopiero krzywa zbierania zależna od patcha dała sensowne tempo. Okazało się też, że wąskim gardłem jest limit Riot, a nie nasza konfiguracja.
- **Błędy 429.** Na początku dostawaliśmy je cały czas. Własny rate limiter z rezerwą dla użytkowników rozwiązał sprawę.
- **Mapa zabójstw.** Przeliczenie współrzędnych z gry na minimapę (odwrócona oś Y, granice mapy) wymagało sporo prób na prawdziwych meczach.
- **Brak wyszukiwarki graczy w Riot API.** Podpowiedzi musieliśmy zbudować sami, z graczy zebranych z meczów.
- **Aktualizacje bezpieczeństwa w trakcie projektu.** Pojawiły się poprawki .NET i PostgreSQL, więc musieliśmy podnieść wersje pakietów (patrz 9.10).

---

## 13. Dynamiczna analiza oprogramowania

Rozdział dotyczy punktów 2–7 sylabusa „Dynamiczna analiza oprogramowania”. Testy w projekcie są minimalne: kilka testów jednostkowych (xUnit, katalog `api.Tests/`), a całość aplikacji sprawdzaliśmy dodatkowo ręcznie (Postman, przeglądarka, logi).

### 13.1. Testy jednostkowe 

Testy jednostkowe są minimalne i obejmują klasy bez zależności od sieci i bazy (`api.Tests/`):

- `MapZonesTests`: strefy mapy i mapowanie pozycji na linie,
- `StatusCodeHelperTests`: kody HTTP zwracane z `ResponseDto`,
- `RiotRateLimiterTests`: limit puli użytkownika (19/s), osobne budżety regionów, spowolnienie puli tła (14/s).

Uruchomienie: `dotnet test api.Tests`. Wynik: 25 testów, 0 niepowodzeń, 0 pominiętych (czas ok. 1 s).

### 13.2. Testy integracyjne 

Współpracę warstw (kontroler → serwis → baza → klient Riot) sprawdzaliśmy ręcznie na uruchomionej aplikacji, wywołując endpointy w Postmanie.

### 13.3. Testy funkcjonalne

Scenariusze z perspektywy użytkownika, sprawdzane ręcznie na działającej aplikacji.

| Nr | Scenariusz | Dane testowe | Oczekiwany wynik |
|---|---|---|---|
| F1 | Wyszukanie gracza po Riot ID | istniejące `Nick#TAG` | profil, rangi, historia meczów |
| F2 | Wyszukanie nieistniejącego gracza | losowy `Nick#TAG` | komunikat o braku gracza (404), brak awarii |
| F3 | Podpowiedzi przy wpisywaniu nicku | prefiks znanego gracza | lista podpowiedzi z `knownPlayers` |
| F4 | Losowanie gracza | – | przejście na profil losowego gracza |
| F5 | Stronicowanie historii meczów | `page=1,2,3`, `pageSize=5` | kolejne strony bez powtórzeń |
| F6 | Szczegóły meczu | `matchId` z historii | scoreboard, wykres złota, obiekty, mapa zabójstw |
| F7 | Mecz bez timeline | mecz bez klatek (co 2. i 3. mecz z crawlera) | widoki bez timeline pokazują brak danych, nie błąd |
| F8 | Statystyki championa na pozycji | champion i pozycja z tier listy | winrate, runy, itemy, skille |
| F9 | Champion bez statystyk na pozycji | rzadka para champion/pozycja | `isSuccess: false`, `statusCode: 404` (patrz 7) |
| F10 | Tier lista | – | championi przydzieleni do S+…D |

### 13.4. Testy wydajności 

Wydajność uwzględniliśmy w projekcie bez osobnych testów obciążeniowych:

- pobieranie brakujących meczów historii równolegle (6.5),
- timeline pobierany tylko dla co trzeciego meczu (6.2),
- czyszczenie bazy partiami po 500 (6.4),
- przeliczanie statystyk w tle (6.3),
- indeks do podpowiedzi graczy (9.7),
- rezerwa 30% limitu Riot API dla użytkowników (6.1).

### 13.5. Debugowanie 

Backend loguje przez `ILogger` (ponad 50 wywołań w kodzie), a to podstawowe źródło danych diagnostycznych. Błędy z rozdziału 9, które wymagały debugowania, to dobre studia przypadku:

| Błąd | Objaw | Jak znaleziona przyczyna | Naprawa |
|---|---|---|---|
| Niespójne `puuid` | błędy i niezgodności w bazie po zmianie klucza | porównanie identyfikatorów z różnych kluczy | jeden klucz do wspólnej bazy, `CRAWLER_ENABLED` (9.1) |
| Błędy `429` | odrzucane zapytania, crawler zabierał limit | logi odpowiedzi Riot i nagłówek `Retry-After` | własny rate limiter (9.3) |
| Aplikacja przestawała działać po kilkunastu godzinach | brak odpowiedzi, błędy połączenia z bazą | sprawdzenie limitów planu bazy | migracja na Aiven (9.9) |
| Zabójstwa w złych miejscach minimapy | punkty poza mapą lub odwrócone | porównanie współrzędnych z prawdziwymi meczami | odwrócenie osi Y i granice mapy (9.6) |
| Wyjątki przy pustych polach | błędy mapowania dla trybów bez pozycji i pustych `challenges` | analiza surowego JSON-a | pola `nullable`, pomijanie nieprawidłowych danych (9.11) |

### 13.6. Narzędzia wspierające dynamiczną analizę 

| Cel | Narzędzie | Uzasadnienie wyboru |
|---|---|---|
| Testy jednostkowe backendu | xUnit | standard w ekosystemie .NET |
| Ręczne testy API | Postman | już używany w projekcie (`postman/`) |
| Debugowanie backendu | debugger Visual Studio / Rider, `ILogger` | punkty przerwania i logi z crawlera |
| Debugowanie frontendu | narzędzia deweloperskie przeglądarki, ESLint | podgląd zapytań sieciowych i błędów w konsoli |
| Śledzenie bazy | logi EF Core, narzędzia panelu Aiven | weryfikacja zapytań SQL i rozmiaru danych |
