using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FootballTCPServer.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FootballTCPServer.Configurations
{
    internal class FootballTeamsConfiguration : IEntityTypeConfiguration<FootballTeamsEntity>
    {
        public void Configure(EntityTypeBuilder<FootballTeamsEntity> builder)
        {
            builder.HasKey(x => x.Id);
            builder.HasMany(p => p.players).WithOne(t => t.team).HasForeignKey(p => p.TeamId);
        }
    }
}
