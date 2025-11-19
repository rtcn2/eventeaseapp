using System;
using System.ComponentModel.DataAnnotations;

namespace EventEaseApp.Models
{
    /// <summary>
    /// Represents an event with a name, date and location.
    /// </summary>
    using System.Collections.Generic;
    public class Event
    {
        /// <summary>
        /// Unique identifier for the event.
        /// </summary>
        public Guid Id { get; set; } = Guid.NewGuid();

        /// <summary>
        /// The event's display name.
        /// </summary>
        [Required(ErrorMessage = "Event name is required.")]
        [StringLength(200, ErrorMessage = "Event name must be 200 characters or less.")]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// The date and time when the event occurs.
        /// </summary>
        [Required(ErrorMessage = "Event date is required.")]
        [DataType(DataType.DateTime)]
        public DateTime Date { get; set; }

        /// <summary>
        /// The location of the event (venue, city, etc.).
        /// </summary>
        [Required(ErrorMessage = "Location is required.")]
        [StringLength(200, ErrorMessage = "Location must be 200 characters or less.")]
        public string Location { get; set; } = string.Empty;

        /// <summary>
        /// List of attendees for this event.
        /// </summary>
        public List<Attendee> Attendees { get; set; } = new();
    }
}