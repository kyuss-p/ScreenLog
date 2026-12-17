using System;
using System.Collections.Generic;
using System.Text;

namespace ScreenLog.Api.Models
{
    public class User
    {
        public int Id { get; set; }
        public required string Username { get; set; }
        public required string Email { get; set; }
        public required string PasswordHash { get; set; }
        public DateTime CreatedAt { get; set; }
        public ICollection<WatchlistEntry> WatchlistEntries { get; set; } = new List<WatchlistEntry>();
    }
}
