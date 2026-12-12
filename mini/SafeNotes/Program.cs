// SafeNotes — навчальний міні-проєкт.
// ⚠️ ВРАЗЛИВА ВЕРСІЯ: містить SQL-ін'єкцію та IDOR навмисно, для демонстрації.
using Microsoft.Data.Sqlite;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

const string ConnectionString = "Data Source=notes.db";
Database.Init(ConnectionString);

// Спрощена "автентифікація": ім'я користувача беремо із заголовка X-User.
static string? GetUser(HttpContext ctx) => ctx.Request.Headers["X-User"].FirstOrDefault();

// GET /notes/{id} — отримати одну нотатку.
// ВРАЗЛИВІСТЬ (IDOR): не перевіряємо, чи нотатка належить поточному користувачу.
app.MapGet("/notes/{id:int}", (int id, HttpContext ctx) =>
{
    if (string.IsNullOrEmpty(GetUser(ctx))) return Results.Unauthorized();

    using var conn = new SqliteConnection(ConnectionString);
    conn.Open();
    var cmd = conn.CreateCommand();
    cmd.CommandText = "SELECT Id, Owner, Text FROM Notes WHERE Id = $id";
    cmd.Parameters.AddWithValue("$id", id);

    using var r = cmd.ExecuteReader();
    if (!r.Read()) return Results.NotFound();
    return Results.Ok(new Note(r.GetInt32(0), r.GetString(1), r.GetString(2)));
});

// GET /notes/search?q=... — пошук у своїх нотатках.
// ВРАЗЛИВІСТЬ (SQL-ін'єкція): q вклеюється прямо в текст SQL-запиту.
app.MapGet("/notes/search", (string? q, HttpContext ctx) =>
{
    var user = GetUser(ctx);
    if (string.IsNullOrEmpty(user)) return Results.Unauthorized();

    using var conn = new SqliteConnection(ConnectionString);
    conn.Open();
    var cmd = conn.CreateCommand();
    cmd.CommandText = "SELECT Id, Owner, Text FROM Notes WHERE Owner = '" + user +
                      "' AND Text LIKE '%" + q + "%'";

    var notes = new List<Note>();
    using var r = cmd.ExecuteReader();
    while (r.Read()) notes.Add(new Note(r.GetInt32(0), r.GetString(1), r.GetString(2)));
    return Results.Ok(notes);
});

app.Run();

record Note(int Id, string Owner, string Text);

static class Database
{
    // Створює таблицю Notes і заповнює тестовими даними (alice і bob).
    public static void Init(string connectionString)
    {
        using var conn = new SqliteConnection(connectionString);
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = """
            DROP TABLE IF EXISTS Notes;
            CREATE TABLE Notes (Id INTEGER PRIMARY KEY, Owner TEXT NOT NULL, Text TEXT NOT NULL);
            INSERT INTO Notes (Id, Owner, Text) VALUES
              (1, 'alice', 'Купити молоко'),
              (2, 'alice', 'Подзвонити мамі'),
              (3, 'bob',   'Пароль від Wi-Fi: bob12345'),
              (4, 'bob',   'PIN картки: 4321');
            """;
        cmd.ExecuteNonQuery();
    }
}
