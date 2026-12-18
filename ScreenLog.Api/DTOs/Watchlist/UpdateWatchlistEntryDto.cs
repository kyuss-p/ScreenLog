using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;
using ScreenLog.Api.Enums;

namespace ScreenLog.Api.DTOs.Watchlist
{
    public class UpdateWatchlistEntryDto
    {
        public WatchStatus Status { get; set; }

        [Range(1.0, 10.0)]
        public double? Rating { get; set; }
    }
}
