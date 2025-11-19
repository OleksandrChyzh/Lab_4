using LibraryTelemetryService;

class Program
{
    static async Task Main(string[] args)
    {
        var telemetryClient = new LibraryTelemetryClient();

        telemetryClient.InitializeConnection();
        await telemetryClient.StartConnectionAsync();
        await telemetryClient.SendTelemetryDataAsync();
        await telemetryClient.CloseConnectionAsync();
    }
}