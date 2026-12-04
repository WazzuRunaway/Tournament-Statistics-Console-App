# Tournament Statistics Console App



A C# console application that imports tournament players and matches from CSV files and generates statistics reports using LINQ.



Built as assignment A04 while studying collections, strings, dates, and LINQ.



## Features



- Player validation and normalization.

- Match validation against registered players.

- Exact and conflicting duplicate detection.

- Overall and date-filtered leaderboards.

- Individual player histories.

- Country statistics.

- Most-active player rankings.

- Import statistics and diagnostic logging.



## Requirements



- .NET 9 SDK.



## Build and Run

Clone the repository and run these commands:

```bash
git clone https://github.com/WazzuRunaway/Tournament-Statistics-Console-App.git
cd Tournament-Statistics-Console-App
dotnet build -c Release
dotnet run -c Release --project "Tournament Statistics Console App/Tournament Statistics Console App.csproj"
```

The sample inputs are stored in `Data/` and automatically copied into the application's output directory during the build.

Paths are resolved relative to the compiled application's directory using `AppContext.BaseDirectory`.

The program runs predefined report requests from `Program.cs`; it does not have an interactive menu.


### Windows PowerShell



```powershell

Copy-Item "Data/players.csv" "Tournament Statistics Console App/players.csv"

Copy-Item "Data/matches.csv" "Tournament Statistics Console App/matches.csv"



Set-Location "Tournament Statistics Console App"

dotnet build -c Release

dotnet run -c Release

```


### Linux or macOS


```bash

cp Data/players.csv "Tournament Statistics Console App/players.csv"

cp Data/matches.csv "Tournament Statistics Console App/matches.csv"



cd "Tournament Statistics Console App"

dotnet build -c Release

dotnet run -c Release

```



Run the application from the project directory as shown above. Input and output paths are relative to the current working directory.



The program runs predefined report requests from `Program.cs`; it does not have an interactive menu.



## Input Format



Both files use UTF-8 text, comma separators, and a header row.



### Players



```csv
Id,Name,CountryCode
1,Alex,RU
2,Boris,RU
3,Eva,DE
```


Player IDs must be positive and unique. Names are trimmed and must not be blank. Country codes are trimmed, converted to uppercase, and validated as two letters.



Different players may share the same name.



### Matches



```csv
Id,Player1Id,Player2Id,Player1Score,Player2Score,CompletedAt
101,1,2,2,0,2026-11-01T10:00:00+08:00
```


Matches require:


- A positive match ID.

- Two different registered players.

- Non-negative integer scores.

- A timestamp matching `yyyy-MM-dd'T'HH:mm:sszzz`.



Players are imported before matches. Invalid rows are rejected and logged.



The bundled sample data deliberately includes invalid records and duplicates.



## Duplicate Handling



The first valid occurrence of a match ID is accepted.



- An identical later occurrence is an exact duplicate.

- A later occurrence with different contents is a conflicting duplicate.

- Both kinds are excluded from report calculations.

- Invalid occurrences do not reserve their IDs.

- Timestamps representing the same instant are treated as equal.

- Swapping player order changes the match contents.



## Scoring and Ranking



| Result | Leaderboard points |
|---|---:|
| Win | 3 |
| Draw | 1 |
| Loss | 0 |



`ScoreFor` is the total scored by a player. `ScoreAgainst` is the total scored by their opponents. `ScoreDifference` is their difference.



Leaderboards are ordered by:



1. Points descending.

2. Score difference descending.

3. Score for descending.

4. Name ascending, using ordinal case-insensitive comparison.

5. Player ID ascending.



Players without matches remain in the leaderboard with zero statistics.



Period reports include the start instant and exclude the end instant. Timestamps are compared as instants, including their UTC offsets.



## Generated Files



| File | Contents |
|---|---|
| `results.csv` | Overall leaderboard |
| `bounded_results.csv` | Period leaderboard |
| `player1.txt` | History for an active player |
| `player6.txt` | History for an inactive player |
| `player999.txt` | Report for an unknown player |
| `RussiaSummary.txt` | RU player count, total points, and average points |
| `DeutschSummary.txt` | DE player count, total points, and average points |
| `Active3.csv` | Three most-active players |
| `ImportStats.txt` | Accepted, invalid, and duplicate match counts |
| `logs.txt` | Import diagnostics and report errors |



The predefined period is:



```text

Start inclusive: 2026-11-01T00:00:00+00:00

End exclusive:   2026-11-05T00:00:00+00:00

```


Reports and logs are saved in `Output/` beside the compiled application.

For a Release build, the directory is:

```text
Tournament Statistics Console App/bin/Release/net9.0/Output/
```

Generated files are overwritten on subsequent runs. Diagnostic console output is redirected to `logs.txt`.

## Implementation



- `Player` represents player data as a record, validates its values, and maintains a static ID lookup.
- `Match` represents match data as a record and maintains match lookup and import counters.
- `Archive` is a singleton that imports data and calculates reports.
- `Writer` saves formatted report lines.
- `Logger` writes timestamped diagnostics.



Lists support report enumeration, while dictionaries support ID lookup and duplicate detection.



LINQ queries filter, project, aggregate, and sort the data. Calls to `ToList()` materialize report results before writing them.



## Current Limitations



- CSV parsing uses `Split(',')`; quoted fields containing commas or newlines are not supported.

- CSV output does not escape special characters in names.

- Player and match registries are static and are intended for one import per process.

- Report requests are configured in code.

- Some empty-result and invalid-argument cases still need improvement.

- The project contains sample data and manual verification examples, but no automated test suite.

