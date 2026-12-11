using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Common.Models;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Context
{
    /// <summary>
    /// Entity Framework Core database context managing Events and Sessions.
    /// 
    /// </summary>
    public class EventDbContext : DbContext
    {
        public EventDbContext(DbContextOptions<EventDbContext> options) //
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

        
    }
}
