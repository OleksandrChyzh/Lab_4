using Microsoft.AspNetCore.SignalR;
using Newtonsoft.Json;
using System;
using System.Reactive.Linq;
using System.Reactive.Subjects;
using System.Collections.Generic;

namespace Server
{
    public class LibraryTelemetryHub : Hub
    {
        private static readonly ISubject<UserActivityData> _activitySubject = new Subject<UserActivityData>();

        public LibraryTelemetryHub() { }

        static LibraryTelemetryHub()
        {
            _activitySubject
                .Where(IsBrowsing)
                .Subscribe(HandleBrowsing);

            _activitySubject
                .Where(IsReading)
                .Select(data => $"{data.Book.Title} — {data.ReadingProgress}%")
                .Subscribe(msg => Console.WriteLine($"📖 Reading Info: {msg}"));

            _activitySubject
                .Where(IsRating)
                .Buffer(3)
                .Subscribe(batch =>
                {
                    Console.WriteLine("⭐ Ratings batch:");
                    foreach (var data in batch)
                        Console.WriteLine($"   {data.Book.Title} — {data.RatingGiven}/5");
                });

            _activitySubject
                .Where(IsOther)
                .Skip(2)
                .Subscribe(HandleOther);

            _activitySubject
                .Where(IsBrowsing)
                .Take(5)
                .Subscribe(data => Console.WriteLine($"👀 Browsed (Take 5): {data.Book.Title}"));

            var ratings = _activitySubject.Where(IsRating);
            var readings = _activitySubject.Where(IsReading);

            ratings.Merge(readings)
                   .Subscribe(data => Console.WriteLine($"🔀 Merged Stream: {data.Book.Title}"));
        }

        private static bool IsBrowsing(UserActivityData data)
            => data.ReadingProgress == 0 && data.RatingGiven == 0 && data.SessionDuration < 10;

        private static bool IsReading(UserActivityData data)
            => data.ReadingProgress > 0 && data.ReadingProgress < 100 && data.RatingGiven == 0;

        private static bool IsRating(UserActivityData data)
            => data.RatingGiven > 0;

        private static bool IsOther(UserActivityData data)
            => !IsBrowsing(data) && !IsReading(data) && !IsRating(data);

        public async Task ProcessMessage(string message)
        {
            var activityData = JsonConvert.DeserializeObject<UserActivityData>(message);
            _activitySubject.OnNext(activityData);
        }

        private static void HandleBrowsing(UserActivityData data)
            => Console.WriteLine($"👀 User viewed '{data.Book.Title}' by {data.Book.Author}");

        private static void HandleOther(UserActivityData data)
            => Console.WriteLine($"💾 '{data.Book.Title}' added to favorites or other action");
    }

    public class UserActivityData
    {
        public decimal ReadingProgress { get; set; }
        public decimal RatingGiven { get; set; }
        public double SessionDuration { get; set; }
        public BookDTO Book { get; set; } = null!;
    }

    public class BookDTO
    {
        public string Title { get; set; } = null!;
        public string Genre { get; set; } = null!;
        public string Author { get; set; } = null!;
    }
}
