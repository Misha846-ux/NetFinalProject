using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FootballTCPServer.Configurations;
using FootballTCPServer.Models;
using Microsoft.EntityFrameworkCore;

namespace FootballTCPServer
{
    internal class FootballDbContext: DbContext
    {
        public DbSet<FootballPlayerEntity> Players { get; set; } = null!;
        public DbSet<FootballTeamsEntity> Teams { get; set; } = null!;
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=Football;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new FootballTeamsConfiguration());
        }
    }
}
