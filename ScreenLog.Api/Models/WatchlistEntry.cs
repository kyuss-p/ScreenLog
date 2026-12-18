using System;
using System.Collections.Generic;
using System.Text;
using ScreenLog.Api.Enums;

namespace ScreenLog.Api.Models
{
    public class WatchlistEntry
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int MediaItemId { get; set; }
        public User User { get; set; } = null!;
        public MediaItem MediaItem { get; set; } = null!;
        public WatchStatus Status { get; set; }
        public double? Rating { get; set; }
        public DateTime AddedAt { get; set; }
    }
}
