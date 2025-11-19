using Microsoft.AspNetCore.SignalR.Client;
using Newtonsoft.Json;

namespace LibraryTelemetryService
{
    public class LibraryTelemetryClient
    {
        private HubConnection hubConnection;
        private Random random = new Random();

        public void InitializeConnection()
        {
            Console.WriteLine("Initializing connection to Library Hub...");

            hubConnection = new HubConnectionBuilder()
                .WithUrl("http://localhost:5000/libraryTelemetry")
                .Build();

            hubConnection.On<string>("ReceiveMessage", (message) =>
            {
                Console.WriteLine("Received Message: " + message);
            });
        }

        public async Task StartConnectionAsync()
        {
            try
            {
                await hubConnection.StartAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error connecting to hub: {ex.Message}");
            }
        }

        public async Task SendTelemetryDataAsync()
        {
            using var timer = new PeriodicTimer(TimeSpan.FromSeconds(1));

            Console.WriteLine("Press any key to stop sending user activity...");
            while (!Console.KeyAvailable)
            {
                await timer.WaitForNextTickAsync();

                if (random.NextDouble() < 0.7) 
                {
                    var activity = GenerateUserActivity();
                    var json = JsonConvert.SerializeObject(activity);
                    await hubConnection.InvokeAsync("ProcessMessage", json);
                }
            }
        }

        private UserActivityDTO GenerateUserActivity()
        {
            var books = new[]
            {
                new BookDTO { Title = "Dune", Genre = "Sci-Fi", Author = "Frank Herbert" },
                new BookDTO { Title = "Pride and Prejudice", Genre = "Romance", Author = "Jane Austen" },
                new BookDTO { Title = "1984", Genre = "Dystopian", Author = "George Orwell" },
                new BookDTO { Title = "The Hobbit", Genre = "Fantasy", Author = "J.R.R. Tolkien" }
            };

            var book = books[random.Next(books.Length)];

            int activityType = random.Next(0, 100);

            if (activityType < 25) 
            {
                return new UserActivityDTO
                {
                    Book = book,
                    ReadingProgress = 0,
                    RatingGiven = 0,
                    SessionDuration = random.NextDouble() * 5
                };
            }
            else if (activityType < 50) 
            {
                return new UserActivityDTO
                {
                    Book = book,
                    ReadingProgress = (decimal)(random.NextDouble() * 100),
                    RatingGiven = 0,
                    SessionDuration = random.NextDouble() * 60
                };
            }
            else if (activityType < 75) 
            {
                return new UserActivityDTO
                {
                    Book = book,
                    ReadingProgress = 100,
                    RatingGiven = random.Next(1, 6),
                    SessionDuration = random.NextDouble() * 10
                };
            }
            else 
            {
                return new UserActivityDTO
                {
                    Book = book,
                    ReadingProgress = 0,
                    RatingGiven = 0,
                    SessionDuration = 0.5
                };
            }
        }

        public async Task CloseConnectionAsync()
        {
            await hubConnection.DisposeAsync();
        }
    }
}
