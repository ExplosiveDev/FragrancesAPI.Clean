using Fragrances.Persistence.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fragrances.Persistence
{
    public class FragrancesDbContext
        (DbContextOptions<FragrancesDbContext> options) : DbContext(options)
    {
        public DbSet<UserEntity> Users { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(FragrancesDbContext).Assembly);

        }
    }
}
