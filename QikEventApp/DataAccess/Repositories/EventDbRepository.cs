using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Common.Interfaces;
using Common.Models;
using DataAccess.Context;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories
{
    /// <summary>
    /// EF Core implementation of <see cref="IEventRepository"/> using constructor
    /// injection to receive <see cref="EventDbContext"/>.
    /// </summary>
    public class EventDbRepository : IEventRepository
    {
        /// <summary>
        /// EF Core DbContext for accessing the database.
        /// </summary>
        
        // Private field to hold the injected DbContext instance.
        private readonly EventDbContext _context;

        /// <summary>
        /// Injects the EF Core DbContext via constructor injection.
        /// </summary>
        public EventDbRepository(EventDbContext context)
        {
            //Assigns the injected DbContext to the private field for use in repository methods.
            _context = context;
        }
        /// Retrieves all events, including their associated sessions, as a queryable collection.
        public IQueryable<Event> GetEvents()
        {
            // Eagerly include Sessions so views and programme generators can display session counts/details.
            return _context.Events.Include(e => e.Sessions);
        }
        // Retrieves a single Event by its Id, including its associated Sessions.
        public Event? GetEventById(int id)
        {
            // Eagerly load the Sessions collection for the specified Event.
            return _context.Events
                .Include(e => e.Sessions)
                .FirstOrDefault(e => e.Id == id);
        }
        
        public void AddEvent(Event eventItem)
        {
            _context.Events.Add(eventItem);
            _context.SaveChanges();
        }
        
        public void AddSession(Session session)
        {
            session.Id = 0;
            session.Event = null; // Ensure EF Core doesn't try to insert a new Event.
            _context.Sessions.Add(session);
            _context.SaveChanges();
        }

        public IQueryable<Session> GetSessionsForEvent(int eventId)
        {
            return _context.Sessions
                .Where(s => s.EventId == eventId)
                .OrderBy(s => s.StartTime);
        }
    }
}
