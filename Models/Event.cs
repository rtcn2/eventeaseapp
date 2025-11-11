using System;
using System.ComponentModel.DataAnnotations;

namespace EventEaseApp.Models
{
    /// <summary>
    /// Represents an event with a name, date and location.
    /// </summary>
    public class Event
    {
        /// <summary>
        /// Unique identifier for the event.
        /// </summary>
        public Guid Id { get; set; } = Guid.NewGuid();

        /// <summary>
        /// The event's display name.
        /// </summary>
        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// The date and time when the event occurs.
        /// </summary>
        [DataType(DataType.DateTime)]
        public DateTime Date { get; set; }

        /// <summary>
        /// The location of the event (venue, city, etc.).
        /// </summary>
        [StringLength(200)]
        public string Location { get; set; } = string.Empty;
    }
}