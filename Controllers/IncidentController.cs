using Microsoft.AspNetCore.Mvc;
using IncidentApi.Data;
using IncidentApi.Models;
using IncidentApi.DTO;
using Microsoft.EntityFrameworkCore;

namespace IncidentApi.Controllers
{
    [ApiController]
    [Route("incidents")]
    public class IncidentController : ControllerBase
    {
        private readonly AppDb _context;

        public IncidentController(AppDb context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Incident>>> GetIncidents()
        {
            return await _context.Incidents.ToListAsync();
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<Incident>> GetIncident(int id)
        {
            var incident = await _context.Incidents.FindAsync(id);
            if (incident == null)
            {
                return NotFound();
            }
            return incident;
        }

        [HttpPost]
        public async Task<ActionResult<Incident>> CreateIncident(IncidentDTO incidentDTO)
        {
            var incident = new Incident
            {
                cTitle = incidentDTO.cTitle,
                cDescription = incidentDTO.cDescription,
                dCreatedAt = incidentDTO.dCreatedAt,
                dDateSolution = incidentDTO.dDateSolution,
                cStatus = incidentDTO.cStatus
            };
            _context.Incidents.Add(incident);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetIncident), new { id = incident.IdIncident }, incident);
        }
    }
}