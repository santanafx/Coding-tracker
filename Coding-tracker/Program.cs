using Microsoft.Data.SqlClient;
using Dapper;

using var connection = new SqlConnection("Server=localhost;Database=db;User Id=admin;Password=Adm1n@2024.;Encrypt=Optional;TrustServerCertificate=True;");
connection.Open();

var tableExists = connection.Query<int>(
    "SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'CodingSessions'"
).First();

if (tableExists == 0)
{
    var createTableSql = @"
    CREATE TABLE CodingSessions (
        Id INT PRIMARY KEY IDENTITY(1,1),
        StartTime DATETIME NOT NULL,
        EndTime DATETIME NULL,
        Duration AS DATEDIFF(MINUTE, StartTime, EndTime),
        Description NVARCHAR(200) NULL,
        CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
    )";

    connection.Execute(createTableSql);
}

while (true)
{
    Console.Clear();
    Console.WriteLine("=== Coding Tracker ===");
    Console.WriteLine("1 - Registrar sessao");
    Console.WriteLine("2 - Listar sessoes");
    Console.WriteLine("0 - Sair");
    Console.Write("Opcao: ");

    var option = Console.ReadLine();

    switch (option)
    {
        case "1":
            RegisterSession(connection);
            break;
        case "2":
            ListSessions(connection);
            break;
        case "0":
            return;
    }
}

static void RegisterSession(SqlConnection connection)
{
    Console.Clear();
    Console.WriteLine("=== Nova Sessao de Codigo ===\n");

    DateTime startTime;
    while (true)
    {
        Console.Write("Inicio (dd/MM/yyyy HH:mm): ");
        if (DateTime.TryParseExact(Console.ReadLine(), "dd/MM/yyyy HH:mm",
            System.Globalization.CultureInfo.InvariantCulture,
            System.Globalization.DateTimeStyles.None, out startTime))
            break;
        Console.WriteLine("Formato invalido!\n");
    }

    DateTime endTime;
    while (true)
    {
        Console.Write("Fim (dd/MM/yyyy HH:mm): ");
        if (DateTime.TryParseExact(Console.ReadLine(), "dd/MM/yyyy HH:mm",
            System.Globalization.CultureInfo.InvariantCulture,
            System.Globalization.DateTimeStyles.None, out endTime))
            break;
        Console.WriteLine("Formato invalido!\n");
    }

    Console.Write("Descricao (opcional): ");
    var description = Console.ReadLine();

    var sql = "INSERT INTO CodingSessions (StartTime, EndTime, Description) VALUES (@StartTime, @EndTime, @Description)";
    connection.Execute(sql, new { StartTime = startTime, EndTime = endTime, Description = description });

    Console.WriteLine("\nSessao registrada!");
    Console.WriteLine("Pressione Enter...");
    Console.ReadLine();
}

static void ListSessions(SqlConnection connection)
{
    Console.Clear();
    Console.WriteLine("=== Sessoes de Codigo ===\n");

    var sessions = connection.Query("SELECT Id, StartTime, EndTime, Duration, Description FROM CodingSessions ORDER BY StartTime DESC");

    foreach (var session in sessions)
    {
        Console.WriteLine($"ID: {session.Id}");
        Console.WriteLine($"Inicio: {((DateTime)session.StartTime):dd/MM/yyyy HH:mm}");
        Console.WriteLine($"Fim: {((DateTime)session.EndTime):dd/MM/yyyy HH:mm}");
        Console.WriteLine($"Duracao: {session.Duration} min");
        Console.WriteLine($"Descricao: {session.Description ?? "Nenhuma"}");
        Console.WriteLine(new string('-', 40));
    }

    Console.WriteLine("\nPressione Enter...");
    Console.ReadLine();
}

