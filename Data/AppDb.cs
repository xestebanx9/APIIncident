using Microsoft.EntityFrameworkCore;
using IncidentApi.Models;

namespace IncidentApi.Data
{
    public class AppDb : DbContext
    {
        public AppDb(DbContextOptions<AppDb> options) : base(options)
        {
        }
        public DbSet<Incident> Incidents { get; set; }
    }
}