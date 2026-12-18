using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;
using ScreenLog.Api.Enums;


namespace ScreenLog.Api.DTOs.Watchlist
{
    public class AddToWatchlistDto
    {
        [Required]
        public int MediaItemId { get; set; }

        public WatchStatus Status { get; set; }

        [Range(1.0, 10.0)]
        public double? Rating { get; set; }
    }
}
