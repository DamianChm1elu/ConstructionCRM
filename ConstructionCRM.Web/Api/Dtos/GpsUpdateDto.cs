using System;

namespace ConstructionCRM.Web.Api.Dtos
{
    public class GpsUpdateDto
    {
        public string RegistrationNumber { get; set; } = string.Empty;
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public decimal Speed { get; set; }
        public DateTime? Timestamp { get; set; }
    }
}
