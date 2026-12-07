using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using EFF_Core_session_2.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
namespace EFF_Core_session_2.Context
{
    public class EventHubDBcontext : DbContext
    {

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("server=.;Database=EFF_Core_session#2;Trusted_Connection=True;TrustServerCertificate=True");

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(EventHubDBcontext).Assembly);
        }

        public DbSet<Attendee> Attendees {  get; set; }

        public DbSet<Organizer> Organizers { get; set; }

     }
}
