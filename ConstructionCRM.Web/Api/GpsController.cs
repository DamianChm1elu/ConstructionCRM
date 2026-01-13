using Microsoft.AspNetCore.Mvc;
using ConstructionCRM.Data;
using ConstructionCRM.Models;
using ConstructionCRM.Web.Api.Dtos;
using Microsoft.EntityFrameworkCore;

namespace ConstructionCRM.Web.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class GpsController : ControllerBase
    {
        private readonly ConstructionContext _context;

        public GpsController(ConstructionContext context)
        {
            _context = context;
        }

        [HttpPost("update")]
        public async Task<IActionResult> UpdateLocation([FromBody] GpsUpdateDto data)
        {
            if (data == null || string.IsNullOrWhiteSpace(data.RegistrationNumber))
            {
                return BadRequest("Invalid data.");
            }

            // Znajdź pojazd po rejestracji
            var vehicle = await _context.Vehicles.FirstOrDefaultAsync(v => v.RegistrationNumber == data.RegistrationNumber);

            // Jeśli nie znaleziono po rejestracji, opcjonalna logika (np. utwórz nowy lub loguj błąd)
            // Na potrzeby MVP: Jeśli nie ma pojazdu, nie zapisujemy.
            if (vehicle == null)
            {
                return NotFound($"Vehicle with registration {data.RegistrationNumber} not found.");
            }

            // Utwórz wpis GPS
            var gpsEntry = new VehicleGPSData
            {
                VehicleId = vehicle.Id,
                Latitude = data.Latitude,
                Longitude = data.Longitude,
                Speed = data.Speed,
                Timestamp = data.Timestamp ?? DateTime.Now,
                // Opcjonalne pola - na razie mock values lub puste
                FuelLevel = 0, 
                Odometer = 0
            };

            _context.VehicleGPSData.Add(gpsEntry);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Location updated", vehicle = vehicle.RegistrationNumber });
        }
    }
}
