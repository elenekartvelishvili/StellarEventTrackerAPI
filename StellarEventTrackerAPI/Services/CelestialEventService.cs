using StellarEventTrackerAPI.Data;
using StellarEventTrackerAPI.Models;
using StellarEventTrackerAPI.DTOs;
namespace StellarEventTrackerAPI.Services
{
    public class CelestialEventService
    {
        private readonly GalaxyDbContext _context;

        public CelestialEventService(GalaxyDbContext context)
        {
            _context = context;
        }

        public List<CelestialEventDTO> GetAllEvents()
        {
            return _context.CelestialEvents
            .Select(e => new CelestialEventDTO
            {
                Title = e.Title,
                EventDate = e.EventDate,
                Type = e.Type
            })
            .ToList();
        }

        public CelestialEvent CreateEvent(CreateCelestialEventDTO dto)
        {
            var entity = new CelestialEvent
            {
                Title = dto.Title,
                Description = dto.Description,
                EventDate = dto.EventDate,
                Type = dto.Type,
                VisibilityLevel = dto.VisibilityLevel
            };
            _context.CelestialEvents.Add(entity);
            _context.SaveChanges();

            return entity;
        }

        public CelestialEventDTO GetEventById(int id)
        {
            var entity = _context.CelestialEvents.FirstOrDefault(x => x.id == id);
            if (entity == null) { return null; }

            return new CelestialEventDTO
            {
                Title = entity.Title,
                EventDate = entity.EventDate,
                Type = entity.Type
            };

        }

        public bool DeleteEvent(int id)
        {
            var entity = _context.CelestialEvents.FirstOrDefault(x => x.id == id);
            if (entity == null) { return false; }

            _context.CelestialEvents.Remove(entity);
            _context.SaveChanges();
            return true;
        }

        public bool UpdateEvent(int id, UpdateCelestialEventDTO dto)
        {
            var updatedEntity=_context.CelestialEvents.FirstOrDefault(x => x.id == id);
            if(updatedEntity == null) { return false; }

            updatedEntity.Title = dto.Title;
            updatedEntity.Description = dto.Description;
            updatedEntity.Type = dto.Type;
            updatedEntity.VisibilityLevel = dto.VisibilityLevel;

            _context.SaveChanges();
            return true;
        }
    }
}
