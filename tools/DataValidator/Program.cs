using Ravenscape.DataValidator;

// Usage: dotnet run --project tools/DataValidator [-- <data folder>]
string dataDirectory = args.Length > 0
    ? args[0]
    : Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", "data"));

Console.WriteLine($"Validando dados em: {dataDirectory}");
var errors = DataValidator.Validate(dataDirectory);
foreach (string error in errors)
    Console.Error.WriteLine($"  ERRO: {error}");

Console.WriteLine(errors.Count == 0 ? "OK: nenhum problema encontrado." : $"{errors.Count} problema(s) encontrado(s).");
return errors.Count == 0 ? 0 : 1;
