using System;
using System.Collections.Generic;
using System.Text;
using ScreenLog.Api.Enums;
using ScreenLog.Api.Models;
using ScreenLog.Api.DTOs.Media;
using ScreenLog.Api.DTOs.Watchlist;

namespace ScreenLog.Api.Extensions
{
    public static class MappingExtensions
    {
        public static MediaItemDto ToDto(this MediaItem item)
        {
            return new MediaItemDto 
            { 
                Id = item.Id, 
                Title = item.Title, 
                ReleaseYear = item.ReleaseYear, 
                Genre = item.Genre, 
                Type = item.Type, 
                DurationMinutes = item.DurationMinutes, 
                Seasons = item.Seasons, 
                Episodes = item.Episodes 
            };
        }

        public static MediaItem ToEntity(this CreateMediaItemDto dto)
        {
            return new MediaItem
            {
                Title = dto.Title,
                ReleaseYear = dto.ReleaseYear,
                Genre = dto.Genre,
                Type = dto.Type,
                DurationMinutes = dto.DurationMinutes,
                Seasons = dto.Seasons,
                Episodes = dto.Episodes
            };
        }

        public static WatchlistEntryDto ToDto(this WatchlistEntry entry)
        {
            return new WatchlistEntryDto
            {
                Id = entry.Id,
                Title = entry.MediaItem.Title,
                ReleaseYear = entry.MediaItem.ReleaseYear,
                Type = entry.MediaItem.Type,
                Status = entry.Status,
                Rating = entry.Rating,
                AddedAt = entry.AddedAt
            };
        }
    }
}
