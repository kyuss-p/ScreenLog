using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;
using ScreenLog.Api.Enums;

namespace ScreenLog.Api.DTOs.Media
{
    public class UpdateMediaItemDto
    {
        [Required]
        [StringLength(200)]
        public required string Title { get; set; }

        [Range(1888, 2050)]
        public int ReleaseYear { get; set; }

        [StringLength(100)]
        public string? Genre { get; set; }

        public MediaType Type { get; set; }

        [Range(1, int.MaxValue)]
        public int? DurationMinutes { get; set; }

        [Range(1, int.MaxValue)]
        public int? Seasons { get; set; }

        [Range(1, int.MaxValue)]
        public int? Episodes { get; set; }
    }
}
