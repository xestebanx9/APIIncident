using System.ComponentModel.DataAnnotations;

namespace IncidentApi.DTO
{
    public class IncidentDTO
    {
        public int IdIncident { get; set; }
        
        [Required]
        public string cTitle { get; set; }
        
        [Required]
        public string cDescription { get; set; }
        
        [Required]
        public DateTime dCreatedAt { get; set; } = DateTime.UtcNow;
        
        [Required]
        public DateTime dDateSolution { get; set; } = DateTime.UtcNow;
        
        [Required]
        public string cStatus { get; set; } = "Open";
    }
}