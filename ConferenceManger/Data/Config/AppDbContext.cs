using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ConferenceManger.Entities;    

namespace ConferenceManger.Data.Config
{
public class AppDbContext : DbContext
    {
        public DbSet<Person>  Persons { get; set; } = null!;
        public DbSet<Event> Events { get; set; } = null!;
        public DbSet<Session> Sessions { get; set; } = null!;
        public DbSet<Speaker> Speakers { get; set; } = null!;
        public DbSet<Participant> Participants { get; set; } = null!;

        public DbSet<Registration> Registrations { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var config = new ConfigurationBuilder()
               .SetBasePath(AppContext.BaseDirectory) 
               .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
               .Build();

            var connectionString = config.GetConnectionString("ConStr");

 
            if (string.IsNullOrEmpty(connectionString))
            {
                connectionString = "Server=DESKTOP-9CAK8MQ;Database=ConferenceDb;Trusted_Connection=True;TrustServerCertificate=True;";
            }
            optionsBuilder.UseSqlServer(connectionString, opt => opt.EnableRetryOnFailure());
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

            foreach (var foreignKey in modelBuilder.Model.GetEntityTypes()
                .SelectMany(e => e.GetForeignKeys()))
            {
                foreignKey.DeleteBehavior = DeleteBehavior.NoAction;
            }
        }



    }
}
