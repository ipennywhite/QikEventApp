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
    /// Represents an individual talk, workshop slot, or session within an Event.
    /// Every Session belongs to exactly one Event.
    /// </summary>
    public class Session
    {
        /// <summary>
        /// Primary key for the Session entity.
        /// </summary>
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// Title of the session.
        /// </summary>
        [Required]
        [StringLength(150)]
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Speaker or presenter leading the session.
        /// </summary>
        [Required]
        [StringLength(150)]
        public string Speaker { get; set; } = string.Empty;

        /// <summary>
        /// Session start timestamp.
        /// </summary>
        [Required]
        public DateTime StartTime { get; set; }

        /// <summary>
        /// Session end timestamp.
        /// </summary>
        [Required]
        public DateTime EndTime { get; set; }

        /// <summary>
        /// Room or hall where the session is delivered.
        /// </summary>
        [Required]
        [StringLength(100)]
        public string Room { get; set; } = string.Empty;

        /// <summary>
        /// Foreign key referencing the parent Event.
        /// </summary>
        [Required]
        [ForeignKey("Event")]
        public int EventId { get; set; }

        /// <summary>
        /// Navigation property back to the parent Event.
        /// </summary>
        public virtual Event? Event { get; set; }
    }
}
