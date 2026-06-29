using Microsoft.EntityFrameworkCore;
using StudentPoral.Web.Models.Entities;

namespace StudentPoral.Web.Data
{
    public class ApplicaionDbContext : DbContext
    {
        public ApplicaionDbContext(DbContextOptions<ApplicaionDbContext> options) : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }
    }
}