# Vzdelávacia hra – bakalárska práca

2D vzdelávacia hra v **Godote 3 a C#**. Hráč si prečíta učebný materiál, odpovedá na otázky a získanými bodmi odomyká ďalšie časti mapy.

Projekt obsahuje tri minihry:

| Hra | Princíp |
| --- | --- |
| Truhlice | Výber odpovedí v plošinovej miestnosti |
| Bludisko | Hľadanie debien s otázkami |
| Koše | Otázky pri prechode plošinovou mapou |

Štvrté a piate dvere sú súčasťou pôvodnej mapy, ich hry nie sú implementované a zostávajú zamknuté.

## Spustenie

Bežné spustenie používa lokálny server aj lokálnu databázu:

```text
Godot C# → PostgREST na 127.0.0.1:3000 → PostgreSQL na 127.0.0.1:5432
```

Potrebné je **Godot 3.5.3 Mono pre Windows**, .NET SDK, .NET Framework 4.7.2, **PostgreSQL 16** a **PostgREST 12**. Bežná verzia Godotu bez Mono ani Godot 4 tento projekt nespustia. Na samostatné modelové testy je potrebné .NET SDK 10.

1. Rozbaľ [Godot 3.5.3 Mono](https://github.com/godotengine/godot/releases/tag/3.5.3-stable).
2. Zostav projekt z koreňového priečinka:

   ```powershell
   ./tools/build.ps1 -GodotPath 'C:/Tools/Godot/Godot_v3.5.3-stable_mono_win64.exe'
   ```

3. V Godote importuj `project.godot` a počkaj na dokončenie importu obrázkov a fontov.
4. Spusti lokálne PostgreSQL a PostgREST podľa postupu nižšie.
5. Spusti projekt klávesom **F5**. Voľbu **Ukážka bez servera** nechaj vypnutú a prihlás sa účtom zo svojej databázy.

Otázky, učebné texty a pridelený test sa načítavajú z databázy cez API. Odpovede sa ukladajú do PostgreSQL a pri návrate na hlavnú mapu sa body načítajú späť zo servera.

Voliteľná **Ukážka bez servera** obsahuje tri otázky v každej hre a učebné texty uložené v klientovi. Slúži na rýchle prezretie hry bez spustenia služieb. Iba v tomto režime môžeš nechať prihlasovacie údaje prázdne a postup sa po zatvorení neukladá.

## Ovládanie

| Kláves | Akcia |
| --- | --- |
| Šípky vľavo/vpravo | Pohyb; výber možnosti v dialógu otázky |
| Šípky hore/dole | Pohyb v bludisku |
| Medzerník | Skok; označenie odpovede pri truhlici alebo v dialógu |
| Enter | Vstup do dverí, zatvorenie učebného textu, odovzdanie odpovede |

Pri textovej otázke napíš odpoveď a potvrď ju Enterom. Na návrat z hry treba odovzdať aj poslednú otázku a dôjsť k výstupným dverám. Ďalšia minihra sa odomkne po získaní aspoň polovice možných bodov v predchádzajúcej.

Úplne správny výber má hodnotu **+1**, čiastočne správny **0** a nesprávny **−1**. Opakované odovzdanie rovnakej otázky body nepridáva. Nový pokus začína s čistým výberom odpovedí.

## Lokálny server a databáza

Klient používa pôvodné PostgREST rozhranie. Základná adresa je v `project.godot` pod `network/api_base_url`, prípadne ju prepíše premenná prostredia `LEARNING_QUEST_API_URL`. Predvolená hodnota je `http://127.0.0.1:3000/`, ukážkový režim je predvolene vypnutý.

### Existujúca databáza

Ak už máš pôvodnú lokálnu databázu, použi svoju existujúcu konfiguráciu PostgRESTu. Napríklad pri pôvodnej inštalácii PostgreSQL 16:

```powershell
./tools/start-server.ps1 -PostgrestPath 'C:/Program Files/PostgreSQL/16/bin/postgrest.exe' -ConfigPath 'C:/Program Files/PostgreSQL/16/bin/tutorial.conf'
```

Skript spustí API na `127.0.0.1:3000`; spojenie s databázou aj databázovú rolu prevezme z konfigurácie. Ak API už beží, druhýkrát ho nespúšťaj. Prihlás sa pôvodným účtom z tejto DB. Konfigurácia s reálnym databázovým heslom nepatrí do repozitára.

### Nová lokálna databáza

Na čistom prostredí použi priloženú schému, API rolu a vzorové dáta. Príkazy `psql` a `postgrest` musia byť v PATH; prípadne zadaj ich umiestnenie cez `-PsqlPath` a `-PostgrestPath`.

```powershell
$env:PGPASSWORD = Read-Host 'Heslo lokálneho PostgreSQL účtu postgres' -MaskInput
./tools/setup-database.ps1

$env:PGHOST = '127.0.0.1'
$env:PGPORT = '5432'
$env:PGUSER = 'postgres'
$env:PGDATABASE = 'learning_quest'
./tools/start-server.ps1
```

`setup-database.ps1` vytvorí novú databázu `learning_quest`. Existujúcu databázu odmietne prepísať. Pre iný názov použi `-DatabaseName` a rovnakú hodnotu nastav v `PGDATABASE`. Konfigurácia `server/postgrest.conf` prevezme pripojenie z premenných PostgreSQL; podporované je aj `PGRST_DB_URI` podľa [dokumentácie PostgRESTu](https://docs.postgrest.org/en/v12/references/configuration.html).

Vzorový študentský účet je **student / student**, učiteľský **teacher / teacher**. Oba majú pridelený test s otázkami a materiálmi pre tri minihry. Administrátor môže cez menu upravovať učebné materiály. Táto možnosť je v offline ukážke vypnutá.

Pôvodné prihlasovacie RPC porovnáva heslo uložené v databáze a klient ho posiela ako parameter požiadavky. Serverový režim patrí do izolovaného školského prostredia s testovacími účtami; pred verejným nasadením vyžaduje samostatné riešenie autentifikácie.

Mapy majú pripravené miesta pre najviac **5 otázok v bludisku** a **6 otázok pri košoch**. Truhlicová hra podporuje najviac **3 možnosti na otázku**. Klient väčší test odmietne s hlásením ešte pred vstupom do hry.

## Štruktúra

```text
Scripts/Core/          prepínanie scén a priebeh hry
Scripts/Models/        otázky, odpovede, bodovanie a postup
Scripts/Networking/    fronta HTTP požiadaviek a ukážkové dáta
Scripts/Gameplay/      hráč, dvere a objekty minihier
Scripts/UI/            menu, učebné texty a dialógy otázok
Scenes/                Godot scény
images/, fonts/        grafika a fonty
database/              PostgreSQL schéma
server/                konfigurácia lokálneho PostgRESTu
tests/                 modelové a integračné kontroly
tools/                 zostavenie a kontrola zdrojov
```

Dvere používajú spoločný skript `GameDoor` s číslom hry, pohybové bariéry spoločný `MovementWall`. Modely sú obyčajné C# triedy bez závislosti od stromu scén. HTTP požiadavky sa spracúvajú postupne a hra sa vytvorí až po načítaní otázok.

## Overenie

```powershell
dotnet run --project tests/Unit/Unit.csproj
./tools/check-resources.ps1
```

Po zostavení C# projektu, importe zdrojov a prvom spustení cez F5 možno spustiť kontrolu prechodov cez hry:

```powershell
& 'C:/Tools/Godot/Godot_v3.5.3-stable_mono_win64.exe' --no-window --path . res://tests/smoke.tscn
```

Táto kontrola výslovne zapína offline dáta, načíta všetky tri herné scény, overí vytvorenie predmetov, bodovanie a návrat do mapy aj menu. Nekontroluje celý fyzický priechod hráča cez každú mapu.

Kontroly skutočného servera spúšťaj proti **oddelenej skúšobnej DB** vytvorenej zo `schema.sql`, `sample-data.sql` a `api-role.sql`. Zapisujú odpovede účtu `student`. Príklad pre testovací PostgREST na porte 3001:

```powershell
./tools/check-api.ps1 -ApiUrl http://127.0.0.1:3001/ -SampleDatabase

$env:LEARNING_QUEST_API_URL = 'http://127.0.0.1:3001/'
$env:LEARNING_QUEST_API_TEST = '1'
& 'C:/Tools/Godot/Godot_v3.5.3-stable_mono_win64.exe' --no-window --path . res://tests/api.tscn
Remove-Item Env:LEARNING_QUEST_API_URL, Env:LEARNING_QUEST_API_TEST
```

API kontrola v Godote používa skutočné prihlásenie, načíta materiály a tri herné scény, odošle odpovede a overí body opätovným načítaním z DB. GitHub Actions okrem zostavenia klienta a modelových testov spúšťa aj PostgreSQL s PostgRESTom a overuje API a ukladanie bodov.

Grafické podklady a fonty sú súčasťou školského projektu. Priložené licenčné súbory pri fontoch zostávajú zachované; celý repozitár nemá pridelenú spoločnú licenciu.
