using System;
using System.Collections.Generic;
using System.Text;
using ScreenLog.Api.Enums;


namespace ScreenLog.Api.DTOs.Watchlist
{
    public class WatchlistEntryDto
    {
        public int Id { get; set; }
        public required string Title { get; set; }
        public int ReleaseYear { get; set; }
        public MediaType Type { get; set; }
        public WatchStatus Status { get; set; }
        public double? Rating { get; set; }
        public DateTime AddedAt { get; set; }
    }
}
