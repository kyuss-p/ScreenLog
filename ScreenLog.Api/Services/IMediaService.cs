using System;
using System.Collections.Generic;
using System.Text;
using ScreenLog.Api.Enums;
using ScreenLog.Api.DTOs.Media;

namespace ScreenLog.Api.Services
{
    public interface IMediaService
    {
        Task<List<MediaItemDto>> GetAllAsync(string? search, MediaType? type, string? genre);
        Task<MediaItemDto?> GetByIdAsync(int id);
        Task<MediaItemDto> CreateAsync(CreateMediaItemDto dto);
        Task<MediaItemDto?> UpdateAsync(int id, UpdateMediaItemDto dto);
        Task<bool> DeleteAsync(int id); 
    }
}
