using MySql.Data.MySqlClient;

var root = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", ".."));
var connectionString = "server=localhost;port=3306;database=unimart_db;user=root;password=;Allow User Variables=True;";

await using var connection = new MySqlConnection(connectionString);
await connection.OpenAsync();

if (args.Contains("--counts"))
{
    await using var command = new MySqlCommand(
        """
        SELECT
          (SELECT COUNT(*) FROM AspNetRoles) AS RoleCount,
          (SELECT COUNT(*) FROM AspNetUsers) AS UserCount,
          (SELECT COUNT(*) FROM AspNetRoleClaims) AS RoleClaimCount;
        """,
        connection);

    await using var reader = await command.ExecuteReaderAsync();
    await reader.ReadAsync();
    Console.WriteLine($"Roles: {reader.GetInt32(0)}, Users: {reader.GetInt32(1)}, Role claims: {reader.GetInt32(2)}");
    return;
}

var scriptName = args.FirstOrDefault(arg => arg.EndsWith(".sql", StringComparison.OrdinalIgnoreCase)) ?? "InitialIdentityMySql.sql";
var scriptPath = Path.IsPathRooted(scriptName)
    ? scriptName
    : Path.Combine(root, "Migrations", scriptName);
var sql = await File.ReadAllTextAsync(scriptPath);
var script = new MySqlScript(connection, sql);
var statementCount = script.Execute();

Console.WriteLine($"Executed statements: {statementCount}");
