using Microsoft.Data.SqlClient;
using Dapper;

using var connection = new SqlConnection("Server=localhost;Database=db;User Id=admin;Password=Adm1n@2024.;Encrypt=Optional;TrustServerCertificate=True;");
connection.Open();

var tableExists = connection.Query<int>(
    "SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'CodingSessions'"
).First();

var tableExists2 = connection.Query<int>(
    "SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Languages'"
).First();

if (tableExists2 == 0)
{
  var createTableSql = @"
    CREATE TABLE Languages (
        Id INT PRIMARY KEY IDENTITY(1,1),
        Name NVARCHAR(200) NULL,
        CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
    )";

  connection.Execute(createTableSql);
}

if (tableExists == 0)
{
  var createTableSql = @"
    CREATE TABLE CodingSessions (
        Id INT PRIMARY KEY IDENTITY(1,1),
        StartTime DATETIME NOT NULL,
        EndTime DATETIME NULL,
        Duration AS DATEDIFF(MINUTE, StartTime, EndTime),
        Description NVARCHAR(200) NULL,
        LanguageId INT NULL,
        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
        FOREIGN KEY (LanguageId) REFERENCES Languages(Id)
    )";

  connection.Execute(createTableSql);
}

string option = "";

while (option != "0")
{
  System.Console.WriteLine("Escolha as opcoes do menu:");
  System.Console.WriteLine("1 - Adicionar dado");
  System.Console.WriteLine("2 - Remover dado");
  System.Console.WriteLine("3 - Atualizar dado");
  System.Console.WriteLine("4 - Listar todos dados");
  System.Console.WriteLine("5 - Ordene os dados por alguma coluna StartTime, EndTime, Description");
  System.Console.WriteLine("6 - Limite o retorno de 2 linhas");
  System.Console.WriteLine("7 - Insira umma nova linguagem");
  System.Console.WriteLine("8 - Listar sessoes com nome da linguagem (INNER JOIN)");
  System.Console.WriteLine("9 - Listar todas as sessoes com linguagem (LEFT JOIN)");
  System.Console.WriteLine("10 - Vincular sessao a uma linguagem");
  System.Console.WriteLine("Digite 0 para sair do programa");

  option = Console.ReadLine();

  if (option == "1")
  {
    System.Console.WriteLine("Insira os dados:");
    System.Console.WriteLine("StartTime = dd/MM/yyyy");

    DateTime.TryParse(Console.ReadLine(), out DateTime startTime);

    System.Console.WriteLine("EndTime = dd/MM/yyyy");

    DateTime.TryParse(Console.ReadLine(), out DateTime endTime);

    System.Console.WriteLine("Description:");

    string description = Console.ReadLine();

    var sql = "INSERT INTO CodingSessions (StartTime, EndTime, Description) VALUES (@StartTime, @EndTime, @Description)";
    connection.Execute(sql, new { StartTime = startTime, EndTime = endTime, Description = description });
  }

  if (option == "2")
  {
    System.Console.WriteLine("Digite o id da linha que deseja remover:");

    var sessions = connection.Query("SELECT * FROM CodingSessions").ToList();

    foreach (var session in sessions)
    {
      Console.WriteLine($"{session.Id} | {session.StartTime} | {session.EndTime} | {session.Description}");
    }

    string selectedOption = Console.ReadLine();

    connection.Execute("DELETE FROM CodingSessions WHERE Id = @Id", new { Id = selectedOption });
  }

  if (option == "3")
  {
    System.Console.WriteLine("Escolha o id:");
    string id = Console.ReadLine();
    System.Console.WriteLine("Insira os dados:");
    System.Console.WriteLine("StartTime = dd/MM/yyyy");

    System.Console.Write("StartTime = dd/MM/yyyy: ");
    if (!DateTime.TryParse(Console.ReadLine(), out DateTime startTime) || startTime < new DateTime(1753, 1, 1))
    {
      System.Console.WriteLine("Data inválida!");
      return;
    }

    System.Console.Write("EndTime = dd/MM/yyyy: ");
    if (!DateTime.TryParse(Console.ReadLine(), out DateTime endTime) || endTime < new DateTime(1753, 1, 1))
    {
      System.Console.WriteLine("Data inválida!");
      return;
    }

    System.Console.Write("Description: ");
    string description = Console.ReadLine();

    connection.Execute("UPDATE CodingSessions SET StartTime = @StartTime, EndTime = @EndTime, Description = @Description WHERE Id = @Id", new { Id = id, StartTime = startTime, EndTime = endTime, Description = description });
  }

  if (option == "4")
  {
    var sessions = connection.Query("SELECT * FROM CodingSessions").ToList();

    foreach (var session in sessions)
    {
      Console.WriteLine($"{session.Id} | {session.StartTime} | {session.EndTime} | {session.Description}");
    }
  }

  if (option == "5")
  {
    System.Console.WriteLine("Escolha a coluna digitando o nome");
    string coluna = Console.ReadLine();
    var sessions = connection.Query($"SELECT * FROM CodingSessions ORDER BY {coluna} DESC");

    var lista = connection.Query("SELECT * FROM CodingSessions").ToList();

    foreach (var item in lista)
    {
      Console.WriteLine($"{item.Id} | {item.StartTime} | {item.EndTime} | {item.Description}");
    }
  }

  if (option == "6")
  {
    var sessions = connection.Query("SELECT TOP 2 * FROM CodingSessions");

    foreach (var session in sessions)
    {
      Console.WriteLine($"{session.Id} | {session.StartTime} | {session.EndTime} | {session.Description}");
    }
  }

  if (option == "7")
  {
    System.Console.WriteLine("Digite o nome da linguagem");
    string name = Console.ReadLine();
    var sql = "INSERT INTO Languages (Name) VALUES (@Name)";
    connection.Execute(sql, new { Name = name });
  }

  if (option == "8")
  {
    var sessions = connection.Query(@"
      SELECT CS.Id, CS.StartTime, CS.EndTime, CS.Description, L.Name AS Language
      FROM CodingSessions CS
      INNER JOIN Languages L ON CS.LanguageId = L.Id
    ").ToList();

    foreach (var session in sessions)
    {
      Console.WriteLine($"{session.Id} | {session.StartTime} | {session.EndTime} | {session.Description} | {session.Language}");
    }
  }

  if (option == "9")
  {
    var sessions = connection.Query(@"
  SELECT CodingSessions.Id, CodingSessions.StartTime, CodingSessions.EndTime, CodingSessions.Description, Languages.Name AS Language
  FROM CodingSessions
  INNER JOIN Languages ON CodingSessions.LanguageId = Languages.Id
    ").ToList();

    foreach (var session in sessions)
    {
      Console.WriteLine($"{session.Id} | {session.StartTime} | {session.EndTime} | {session.Description} | {session.Language}");
    }
  }

  if (option == "10")
  {
    var sessions = connection.Query("SELECT * FROM CodingSessions").ToList();
    Console.WriteLine("Sessoes disponiveis:");
    foreach (var session in sessions)
    {
      Console.WriteLine($"{session.Id} | {session.Description}");
    }

    System.Console.WriteLine("Digite o Id da sessao:");
    string sessionId = Console.ReadLine();

    var languages = connection.Query("SELECT * FROM Languages").ToList();
    Console.WriteLine("Linguagens disponiveis:");
    foreach (var lang in languages)
    {
      Console.WriteLine($"{lang.Id} | {lang.Name}");
    }

    System.Console.WriteLine("Digite o Id da linguagem:");
    string languageId = Console.ReadLine();

    connection.Execute("UPDATE CodingSessions SET LanguageId = @LanguageId WHERE Id = @Id", new { LanguageId = languageId, Id = sessionId });
  }
}






