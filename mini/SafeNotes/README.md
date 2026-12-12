# SafeNotes — міні-проєкт «Безпечні нотатки»

Маленький API нотаток: спершу з двома дірками (SQL-ін'єкція, IDOR), потім виправлений.
Звіт: [REPORT.md](REPORT.md).

## Як запустити

```bash
cd mini/SafeNotes
dotnet run            # API на http://localhost:5000
./run-checks.sh       # в іншому терміналі: 5 перевірочних запитів
```

Або відкрий [checks.http](checks.http) у VS Code (REST Client) / Rider.

## Як побачити вразливу версію

```bash
git checkout 325ae5d -- Program.cs   # коміт "vulnerable"
dotnet run
./run-checks.sh
git checkout HEAD -- Program.cs      # повернути виправлену
```

База `notes.db` перестворюється з тестовими даними при кожному запуску.
