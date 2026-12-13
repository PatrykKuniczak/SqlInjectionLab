using Npgsql;

const string connectionString =
    "Host=localhost;Port=5432;Database=sqli_lab;Username=postgres;Password=postgres";

await using var connection = new NpgsqlConnection(connectionString);
await connection.OpenAsync();

Console.WriteLine("=== SQL INJECTION LAB ===");

// 1. Tworzenie tabeli
var createTable = """
    CREATE TABLE IF NOT EXISTS Klienci (
        Id SERIAL PRIMARY KEY,
        Imie VARCHAR(100),
        Nazwisko VARCHAR(100),
        Email VARCHAR(150) UNIQUE,
        Telefon VARCHAR(30)
    );
    """;

await using (var command = new NpgsqlCommand(createTable, connection))
{
    await command.ExecuteNonQueryAsync();
}

// 2. Seeder
var seedSql = """
    INSERT INTO Klienci (Imie, Nazwisko, Email, Telefon)
    VALUES (@imie, @nazwisko, @email, @telefon)
    ON CONFLICT (Email) DO NOTHING;
    """;

var clients = new[]
{
    ("Jan", "Kowalski", "jan@example.com", "500100200"),
    ("Anna", "Nowak", "anna@example.com", "500200300"),
    ("Piotr", "Wisniewski", "piotr@example.com", "500300400"),
    ("Maria", "Zielinska", "maria@example.com", "500400500"),
    ("Adam", "Wojcik", "adam@example.com", "500500600")
};

foreach (var client in clients)
{
    await using var command = new NpgsqlCommand(seedSql, connection);

    command.Parameters.AddWithValue("imie", client.Item1);
    command.Parameters.AddWithValue("nazwisko", client.Item2);
    command.Parameters.AddWithValue("email", client.Item3);
    command.Parameters.AddWithValue("telefon", client.Item4);

    await command.ExecuteNonQueryAsync();
}

Console.WriteLine("Baza przygotowana.\n");

// 3. Menu
while (true)
{
    Console.WriteLine("1. Wyszukiwanie podatne na SQL Injection");
    Console.WriteLine("2. Wyszukiwanie bezpieczne");
    Console.WriteLine("0. Wyjście");
    Console.Write("\nWybierz: ");

    var option = Console.ReadLine();

    if (option == "0")
        break;

    if (option != "1" && option != "2")
    {
        Console.WriteLine("Nieprawidłowa opcja.\n");
        continue;
    }

    Console.Write("\nWpisz frazę wyszukiwania: ");
    var search = Console.ReadLine() ?? "";

    if (option == "1")
        await VulnerableSearch(connection, search);
    else
        await SafeSearch(connection, search);
}

// 4. CELOWO PODATNA METODA
static async Task VulnerableSearch(
    NpgsqlConnection connection,
    string search)
{
    Console.WriteLine("\n[TRYB PODATNY]");

    // Celowo niebezpieczna interpolacja danych użytkownika.
    // Wyłącznie demonstracyjne zapytanie SELECT.
    var sql = $"""
        SELECT Id, Imie, Nazwisko, Email, Telefon
        FROM Klienci
        WHERE Imie ILIKE '%{search}%'
           OR Nazwisko ILIKE '%{search}%'
           OR Email ILIKE '%{search}%'
        ORDER BY Nazwisko;
        """;

    Console.WriteLine("\nWykonywane zapytanie:\n");
    Console.WriteLine(sql);
    Console.WriteLine();

    try
    {
        await using var command =
            new NpgsqlCommand(sql, connection);

        await using var reader =
            await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            Console.WriteLine(
                $"{reader["Id"]} | " +
                $"{reader["Imie"]} | " +
                $"{reader["Nazwisko"]} | " +
                $"{reader["Email"]} | " +
                $"{reader["Telefon"]}");
            Console.WriteLine();
        }
    }
    catch (PostgresException ex)
    {
        Console.WriteLine("Błąd PostgreSQL:");
        Console.WriteLine(ex.MessageText);
    }
}

// 5. WERSJA BEZPIECZNA
static async Task SafeSearch(
    NpgsqlConnection connection,
    string search)
{
    Console.WriteLine("\n[TRYB BEZPIECZNY]");

    var sql = """
        SELECT Id, Imie, Nazwisko, Email, Telefon
        FROM Klienci
        WHERE Imie ILIKE @search
           OR Nazwisko ILIKE @search
           OR Email ILIKE @search
        ORDER BY Nazwisko;
        """;

    try
    {
        await using var command =
            new NpgsqlCommand(sql, connection);

        command.Parameters.AddWithValue(
            "search",
            $"%{search}%"
        );

        await using var reader =
            await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            Console.WriteLine(
                $"{reader["Id"]} | " +
                $"{reader["Imie"]} | " +
                $"{reader["Nazwisko"]} | " +
                $"{reader["Email"]} | " +
                $"{reader["Telefon"]}");
        }
    }
    catch (PostgresException ex)
    {
        Console.WriteLine("Błąd PostgreSQL:");
        Console.WriteLine(ex.MessageText);
    }
}

Console.WriteLine("Koniec programu.");
