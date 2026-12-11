using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Common.Models;

namespace Common.Interfaces
{
    /// <summary>
    /// Abstraction for event and session persistence operations so controllers
    /// and services remain decoupled from EF Core and concrete data stores.
    /// </summary>
    public interface IEventRepository
    {
        /// <summary>
        /// Retrieves all events as a queryable collection.
        /// expected to include associated sessions for each event to facilitate views and programme generation.
        /// expected to be implemented using EF Core's Include method to eagerly load sessions.
        /// exposed as a method in the repository interface to abstract away the underlying data access technology and promote testability.
        /// 
        /// </summary>
        IQueryable<Event> GetEvents(); //Retrieves or abstracts all events as a queryable collection.

        /// <summary>
        /// Retrieves a single event by ID, including its associated sessions.
        /// </summary>
        Event? GetEventById(int id); 

        /// <summary>
        /// Persists a new event to the data store.
        /// </summary>
        void AddEvent(Event eventItem); 

        /// <summary>
        /// Persists a new session associated with an event.
        /// </summary>
        void AddSession(Session session);

        /// <summary>
        /// Retrieves or abstracts all sessions scheduled for a given event ID.
        /// </summary>
        IQueryable<Session> GetSessionsForEvent(int eventId);
    }
}
