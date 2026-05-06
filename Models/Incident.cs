using System;
using System.ComponentModel.DataAnnotations;

namespace IncidentApi.Models
{
    public class Incident
    {
        [Key]
        public int IdIncident { get; set; }
        
        [Required]
        public string cTitle { get; set; }

        public string cDescription { get; set; }

        public DateTime dCreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime dDateSolution { get; set; } = DateTime.UtcNow;

        public string cStatus { get; set; } = "Open";

    }
}