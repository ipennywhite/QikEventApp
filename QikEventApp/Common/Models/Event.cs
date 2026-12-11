using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Common.Models
{
    /// <summary>
    /// Represents an event (such as a conference, seminar, or workshop)
    /// that can contain multiple scheduled sessions.
    /// Annotated with data validation attributes to enforce constraints on properties.
    /// </summary>
    public class Event
    {
        /// <summary>
        /// Primary key for the Event entity.
        /// </summary>
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// Event title displayed in catalogues, posters, and programmes.
        /// </summary>
        [Required]
        [StringLength(150)]
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Detailed overview of the event.
        /// </summary>
        [Required]
        [StringLength(2000)]
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// Scheduled date and time of the event.
        /// </summary>
        [Required]
        public DateTime Date { get; set; }

        /// <summary>
        /// Physical or hosted location where the event takes place.
        /// </summary>
        [Required]
        [StringLength(200)]
        public string Venue { get; set; } = string.Empty;

        /// <summary>
        /// Event category (e.g., Conference, Seminar, Workshop).
        /// </summary>
        [Required]
        [StringLength(100)]
        public string Category { get; set; } = string.Empty;

        /// <summary>
        /// Name of the person or organisation hosting the event.
        /// </summary>
        [Required]
        [StringLength(150)]
        public string Organiser { get; set; } = string.Empty;

        /// <summary>
        /// Ticket price configured with explicit SQL decimal precision.
        /// </summary>
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        [Range(0, 100000)]
        public decimal TicketPrice { get; set; }

        /// <summary>
        /// Maximum attendee capacity for the event.
        /// </summary>
        [Required]
        [Range(1, 100000)]
        public int Capacity { get; set; }

        /// <summary>
        /// Optional relative path to an event image asset.
        /// </summary>
        [StringLength(500)]
        public string? ImagePath { get; set; }

        /// <summary>
        /// Navigation property representing all sessions belonging to this event (one-to-many).
        /// </summary>
        public virtual ICollection<Session> Sessions { get; set; } = new List<Session>();
    }
}
