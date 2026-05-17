using Checkup.Services;

try
{
    var baseDirectory = AppContext.BaseDirectory;

    var database = new DatabaseService(baseDirectory);
    await database.InitializeAsync().ConfigureAwait(false);

    using var httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(60) };
    var runner = new CheckRunner(baseDirectory, database, httpClient);
    await runner.RunAllAsync().ConfigureAwait(false);

    return 0;
}
catch (Exception ex)
{
    Console.Error.WriteLine(ex);
    return 1;
}
