using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StellarEventTrackerAPI.DTOs;
using StellarEventTrackerAPI.Models;
using StellarEventTrackerAPI.Services;

namespace StellarEventTrackerAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CelestialEventsController : ControllerBase
    {
        private readonly CelestialEventService _service;

        public CelestialEventsController(CelestialEventService service)
        {
            _service = service;
        }

        [Authorize]
        [HttpGet]

        public IActionResult GetAllEvents()
        {
            return Ok(_service.GetAllEvents());
        }
        [Authorize]
        [HttpPost]

        public IActionResult CreateEvent(CreateCelestialEventDTO dto) {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var entity= _service.CreateEvent(dto);
            return  CreatedAtAction(nameof(GetEventById), new { id=entity.id}, dto);

        }
        [Authorize]
        [HttpGet("{id}")] 

        public IActionResult GetEventById(int id)
        {
            var result = _service.GetEventById(id);

            if (result == null) { return NotFound(); }

            return Ok(result);
        }
        [Authorize]
        [HttpDelete("{id}")]
        public IActionResult DeleteEvent(int id)
        {
           var success=_service.DeleteEvent(id);
            if (!success) { return NotFound(); }
            return NoContent();
        }
        [Authorize]
        [HttpPut("{id}")]
        public IActionResult UpdateEvent(int id, UpdateCelestialEventDTO dto)
        {
            var success =_service.UpdateEvent(id, dto);

            if(!success)
            {
                return NotFound();
            }
            return NoContent();
        }


    }
}