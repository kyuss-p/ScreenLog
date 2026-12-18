using ScreenLog.Api.Data;
using ScreenLog.Api.DTOs.Media;
using ScreenLog.Api.Enums;
using ScreenLog.Api.Extensions;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace ScreenLog.Api.Services
{
    public class MediaService : IMediaService
    {
        private readonly AppDbContext _context;

        public MediaService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<MediaItemDto>> GetAllAsync(string? search, MediaType? type, string? genre)
        {
            var query = _context.MediaItems.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(t => t.Title.ToLower().Contains(search.ToLower()));
            }

            if (type.HasValue)
            {
                query = query.Where(m => m.Type == type.Value);
            }

            if (!string.IsNullOrWhiteSpace(genre))
            {
                query = query.Where(m => m.Genre != null && m.Genre.ToLower().Contains(genre.ToLower()));
            }

            var items = await query.ToListAsync();
            return items.Select(m => m.ToDto()).ToList();
        }

        public async Task<MediaItemDto?> GetByIdAsync(int id)
        {
            var item = await _context.MediaItems.FindAsync(id);

            if (item == null)
            {
                return null;
            }
            else
            {
                return item.ToDto();
            }
        }

        public async Task<MediaItemDto> CreateAsync(CreateMediaItemDto dto)
        {
            var item = dto.ToEntity();

            _context.MediaItems.Add(item);

            await _context.SaveChangesAsync();

            return item.ToDto();
        }

        public async Task<MediaItemDto?> UpdateAsync(int id, UpdateMediaItemDto dto)
        {
            var item = await _context.MediaItems.FindAsync(id);

            if (item == null)
            {
                return null;
            }

            item.Title = dto.Title;
            item.ReleaseYear = dto.ReleaseYear;
            item.Genre = dto.Genre;
            item.Type = dto.Type;
            item.DurationMinutes = dto.DurationMinutes;
            item.Seasons = dto.Seasons;
            item.Episodes = dto.Episodes;

            await _context.SaveChangesAsync();

            return item.ToDto();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var item = await _context.MediaItems.FindAsync(id);

            if (item == null)
            {
                return false;
            }

            _context.MediaItems.Remove(item);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
