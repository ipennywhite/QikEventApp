using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Common.Models;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Context
{
    /// <summary>
    /// Entity Framework Core database context managing Events and Sessions.
    /// </summary>
    public class EventDbContext : DbContext
    {
        public EventDbContext(DbContextOptions<EventDbContext> options)
            : base(options)
        {
        }

        /// <summary>
        /// Events table in the database.
        /// </summary>
        public DbSet<Event> Events { get; set; }

        /// <summary>
        /// Sessions table in the database.
        /// </summary>
        public DbSet<Session> Sessions { get; set; }

        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    // Configure the database provider and connection string here if needed.
        //    // Example for SQL Server:
        //    // optionsBuilder.UseSqlServer("YourConnectionStringHere");
        //    optionsBuilder.UseLazyLoadingProxies();
        //}
    }
}
