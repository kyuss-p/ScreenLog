using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using ScreenLog.Api.DTOs.Media;
using ScreenLog.Api.Enums;
using ScreenLog.Api.Services;

namespace ScreenLog.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MediaController : ControllerBase
    {
        private readonly IMediaService _mediaService;

        public MediaController(IMediaService mediaService)
        {
            _mediaService = mediaService;
        }

        [HttpGet]
        public async Task<ActionResult<List<MediaItemDto>>> GetAll([FromQuery] string? search, [FromQuery] MediaType? type, [FromQuery] string? genre)
        {
            var items = await _mediaService.GetAllAsync(search, type, genre);

            return Ok(items);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<MediaItemDto>> GetById(int id)
        {
            var item = await _mediaService.GetByIdAsync(id);

            if (item == null)
            {
                return NotFound();
            }

            return Ok(item);
        }

        [HttpPost]
        public async Task<ActionResult<MediaItemDto>> Create([FromBody] CreateMediaItemDto dto)
        {
            var created = await _mediaService.CreateAsync(dto);

            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<MediaItemDto>> Update(int id, [FromBody] UpdateMediaItemDto dto)
        {
            var updated = await _mediaService.UpdateAsync(id, dto);

            if (updated == null)
            {
                return NotFound();
            }

            return Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _mediaService.DeleteAsync(id);

            if (!deleted)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}
