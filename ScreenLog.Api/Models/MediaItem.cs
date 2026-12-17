using System;
using System.Collections.Generic;
using System.Text;
using ScreenLog.Api.Enums;

namespace ScreenLog.Api.Models
{
    public class MediaItem
    {
        public int Id { get; set; }
        public required string Title { get; set; }
        public int ReleaseYear { get; set; }
        public string? Genre { get; set; }
        public MediaType Type { get; set; }
        public int? DurationMinutes { get; set; }
        public int? Seasons { get; set; }
        public int? Episodes { get; set; }
        public ICollection<WatchlistEntry> WatchlistEntries { get; set; } = new List<WatchlistEntry>();
    }
}
